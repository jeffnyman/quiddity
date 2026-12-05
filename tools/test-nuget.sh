#!/usr/bin/env bash
# Tests a NuGet package made by tools/pack-nuget.sh as a program using it would: builds
# tools/nuget-consumer outside the repository against the package alone, then runs it
# with the Internal folder the package installed made read-only, so that compiling a kit
# again would fail. With --aot RID, also publishes it with NativeAOT for RID and runs that.
#
#   tools/test-nuget.sh VERSION PACKAGES [--aot RID]
#
# PACKAGES is the folder holding Quiddity.VERSION.nupkg.
set -euo pipefail
version=$1; packages=$(cd "$2" && pwd); aot=${4:-}
[ "${3:-}" = "--aot" ] || aot=""
root=$(cd "$(dirname "$0")/.." && pwd)
work=$(mktemp -d)
native() { if command -v cygpath > /dev/null; then cygpath -w "$1"; else echo "$1"; fi; }
writable() { if [ "$OSTYPE" = msys ] || [ "$OSTYPE" = cygwin ]; then attrib -R "$(native "$1")\\*" //S //D > /dev/null; else chmod -R u+w "$1"; fi; }
readonly() { if [ "$OSTYPE" = msys ] || [ "$OSTYPE" = cygwin ]; then attrib +R "$(native "$1")\\*" //S //D > /dev/null; else chmod -R a-w "$1"; fi; }
trap 'writable "$work"; rm -rf "$work"' EXIT

cp "$root/tools/nuget-consumer/Program.cs" "$root/tools/nuget-consumer/Consumer.csproj" "$work/"
cat > "$work/nuget.config" <<XML
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
    <add key="quiddity" value="$(native "$packages")" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
</configuration>
XML
# A cache of its own, so that a package remade with the same version is not stale
export NUGET_PACKAGES="$work/packages"

run() {
  local folder=$1 exe=$1/Consumer
  [ -d "$folder/Internal" ] && [ -d "$folder/Pipelines" ] || { echo "test-nuget.sh: no Internal or Pipelines in $folder" >&2; exit 1; }
  readonly "$folder/Internal"
  (cd "$work" && "$exe")
}

cd "$work"
dotnet build -c Release -p:QuiddityVersion="$version" -o "$work/build" -nologo -v q
echo "test-nuget.sh: built"
run "$work/build"
dotnet publish -c Release -p:QuiddityVersion="$version" -o "$work/publish" -nologo -v q
echo "test-nuget.sh: published"
run "$work/publish"
if [ -n "$aot" ]; then
  dotnet publish -c Release -r "$aot" -p:PublishAot=true -p:QuiddityVersion="$version" -o "$work/aot" -nologo -v q
  echo "test-nuget.sh: published with NativeAOT for $aot"
  run "$work/aot"
fi
echo "test-nuget.sh: the package works"
