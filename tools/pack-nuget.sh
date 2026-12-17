#!/usr/bin/env bash
# Makes the NuGet package Quiddity (src/Quiddity.Embedding): the library, with every
# Quiddity assembly it uses, Inform's built-in resources with their kits compiled for
# both Glulx and the Z-machine (so that a program using the package need not compile
# them, and can run from a folder it cannot write to), and inter's own pipelines.
#
#   tools/pack-nuget.sh VERSION OUT       for example: tools/pack-nuget.sh 0.2.0 dist
#
# Writes OUT/Quiddity.VERSION.nupkg. Runs on Linux, macOS and Windows (Git Bash).
set -euo pipefail
version=$1; out=$2
root=$(cd "$(dirname "$0")/.." && pwd)
mkdir -p "$out"
out=$(cd "$out" && pwd)
scratch=$(mktemp -d)
trap 'rm -rf "$scratch"' EXIT

# Inform's resources, inter's pipelines and the Inform 6 libraries, as building
# quiddity-inbuild installs them beside it
dotnet build "$root/src/Quiddity.InbuildTool" -c Release -p:Version="$version" -o "$scratch/inbuild" -nologo -v q
mkdir "$scratch/resources"
cp -R "$scratch/inbuild/Internal" "$scratch/inbuild/Pipelines" "$scratch/inbuild/Inform6Libraries" "$scratch/resources/"

# The kits, compiled by building a project for each virtual machine. The tool is run by
# its own executable, as it finds the other tools' resources beside it; and inbuild
# reports success even when a tool it runs fails, so its output is checked.
cd "$scratch"
inbuild/quiddity-inbuild -create Kits.inform > /dev/null
for format in Inform6/32 Inform6/16; do
  inbuild/quiddity-inbuild -internal resources/Internal "-format=$format" -build -project Kits.inform > build.log 2>&1 || true
  if grep -q "Build failed" build.log || ! grep -q -- "-build-kit" build.log; then
    cat build.log; echo "pack-nuget.sh: could not build the kits for $format" >&2; exit 1
  fi
  echo "pack-nuget.sh: compiled $(grep -c -- '-build-kit' build.log) kits for $format"
done
echo "pack-nuget.sh: $(find resources/Internal -name '*.interb' | wc -l) compiled kit files"

dotnet pack "$root/src/Quiddity.Embedding" -c Release -p:Version="$version" \
  -p:QuiddityPackageResources="$scratch/resources" -o "$out" -nologo -v q
echo "pack-nuget.sh: wrote $out/Quiddity.$version.nupkg"
