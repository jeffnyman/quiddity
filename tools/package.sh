#!/usr/bin/env bash
# Builds a distributable copy of Quiddity for one platform: the quiddity command,
# quiddity-inbuild, and the language server quiddity-lsp, each compiled ahead of time (NativeAOT) to a single
# native executable, which needs no .NET installation; beside them, Inform's built-in
# resources (Internal), with every kit already compiled, and inter's pipelines; and the
# license, notice, and record of changes from upstream. NativeAOT compiles only for the platform it runs on, so run
# this once on each.
#   tools/package.sh <runtime-id> <version> <out-dir>
# for example: tools/package.sh linux-x64 0.1.0 dist
# Writes <out-dir>/quiddity-<version>-<runtime-id>/ and an archive of it beside it:
# .zip for Windows, .tar.gz otherwise.
set -euo pipefail
rid=$1; version=$2; out=$3
root=$(cd "$(dirname "$0")/.." && pwd)
mkdir -p "$out"
out=$(cd "$out" && pwd)
name=quiddity-$version-$rid
stage=$out/$name
rm -rf "$stage" "$stage.zip" "$stage.tar.gz"

dotnet publish "$root/src/Quiddity.Command" -c Release -r "$rid" -p:PublishAot=true \
  -p:Version="$version" -o "$stage"
dotnet publish "$root/src/Quiddity.InbuildTool" -c Release -r "$rid" -p:PublishAot=true \
  -p:Version="$version" -o "$stage"
dotnet publish "$root/src/Quiddity.LanguageServer" -c Release -r "$rid" -p:PublishAot=true \
  -p:Version="$version" -o "$stage"
# Only the executables and what they read: not symbols, nor the configuration files of
# the other tools, which are compiled into them
rm -rf "$stage"/*.pdb "$stage"/*.dbg "$stage"/*.dSYM "$stage"/*.runtimeconfig.json "$stage"/*.deps.json
cp "$root/LICENSE" "$root/NOTICE" "$root/CHANGES-FROM-UPSTREAM.md" "$stage/"
case "$rid" in linux-*) "$root/tools/inform6-libraries/capitals.sh" "$stage/Inform6Libraries" ;; esac
cat > "$stage/README.txt" <<TEXT
Quiddity $version ($rid)

A port of the Inform 7 toolchain to C#: see https://github.com/jeffnyman/quiddity.
quiddity makes, builds, releases, plays, tests and checks Inform 7 projects and
Inform 6 programs, with Inform's built-in resources from the Internal folder beside
it. For example:

  quiddity new Hello.inform
  quiddity build Hello.inform
  quiddity play Hello.inform
  quiddity release Hello.inform

"quiddity help" lists its verbs. Given upstream's flags instead of a verb, it's the
compiler, as upstream's inform7.

quiddity-inbuild compiles and releases Inform 7 projects as upstream's inbuild does,
taking the same flags. For example:

  quiddity-inbuild -create Hello.inform
  quiddity-inbuild -build -project Hello.inform
  quiddity-inbuild -release -build -project Hello.inform

quiddity-lsp is Quiddity's language server, which an editor runs to show the problems
in a story's source text as it is written, and its headings as an outline.

Licensed under the Artistic License 2.0 (LICENSE); see NOTICE for attribution, and
CHANGES-FROM-UPSTREAM.md for how Quiddity differs from Inform.
TEXT

# On macOS, the executables are signed with a Developer ID when QUIDDITY_SIGN_IDENTITY
# names one (see tools/macos-sign.sh), for the release to send to Apple's notary
# service. Otherwise they're not signed, so the system may hold back a downloaded copy
case "$rid" in
  osx-*) if [ -n "${QUIDDITY_SIGN_IDENTITY:-}" ]; then
      for code in "$stage"/*; do
        if [ -f "$code" ] && file -b "$code" | grep -q Mach-O; then "$root/tools/macos-sign.sh" "$code"; fi
      done
    else cat >> "$stage/README.txt" <<'TEXT'

quiddity, quiddity-inbuild and quiddity-lsp are not signed, so macOS refuses to run a downloaded copy until it is
released from quarantine. In Terminal, in the folder this file is in:

  xattr -dr com.apple.quarantine .
TEXT
    fi
  ;;
  # (The release signs them afterwards, with QUIDDITY_WINDOWS_SIGNED set to say so.)
  win-*) if [ "${QUIDDITY_WINDOWS_SIGNED:-}" != true ]; then cat >> "$stage/README.txt" <<'TEXT'

quiddity.exe, quiddity-inbuild.exe and quiddity-lsp.exe are not signed, so Windows may warn about a downloaded copy
(SmartScreen's "Windows protected your PC"). To clear the mark of the download, in
PowerShell, in the folder this file is in:

  Get-ChildItem -Recurse | Unblock-File
TEXT
    fi
  ;;
esac

# Compile the kits now, by building a project with the copy's own resources, given by a
# relative path so that the compiled kits record no path of this machine
scratch=$(mktemp -d)
trap 'rm -rf "$scratch"' EXIT
(cd "$stage" && ./quiddity-inbuild -create "$scratch/Kits.inform" > /dev/null &&
  ./quiddity-inbuild -internal Internal -build -project "$scratch/Kits.inform" > "$scratch/build.log" 2>&1) || {
  cat "$scratch/build.log"; echo "package.sh: could not build the kits" >&2; exit 1; }
echo "package.sh: compiled $(grep -c -- '-build-kit' "$scratch/build.log") kits"

cd "$out"
case "$rid" in
  # Windows' own tar (bsdtar), which writes zip files
  win-*) "$(cygpath -u "$SYSTEMROOT")/System32/tar.exe" -a -cf "$name.zip" "$name" ;;
  *) tar -czf "$name.tar.gz" "$name" ;;
esac
echo "package.sh: wrote $stage and its archive"
