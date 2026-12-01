#!/usr/bin/env bash
#
# Regenerate the modular C for every tool from the upstream snapshot.
#
# Usage: oracle/regenerate.sh
#
# Requires the .NET 10 SDK (oracle/split.cs runs as a file-based program).
# Replaces oracle/<tool>/ entirely for each tool.

set -euo pipefail

HERE=$(cd "$(dirname "$0")" && pwd)
ROOT=$(cd "$HERE/.." && pwd)

for tool in inform7 inter inbuild inblorb; do
  rm -rf "$HERE/$tool"
  (cd "$ROOT" && dotnet run oracle/split.cs -- "upstream/src/$tool/$tool.c" "$tool" "oracle/$tool")
done
