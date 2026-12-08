#!/usr/bin/env bash
# Records what intest itself prints for each comparison of Quiddity.Intest's corpus
# (tests/Quiddity.Intest.Tests/Data/cases.tsv, made by tools/intest/corpus.py), into
# tests/Quiddity.Intest.Tests/Data/references. Run in WSL, beside the reference build:
#
#   bash tools/intest/capture.sh [~/quiddity-ref]
#
# The probe (tools/intest/probe.c) is compiled with the reference build's tangled
# intest.c, as intest itself is compiled, with intest's main renamed out of the way.
set -euo pipefail
ref=${1:-$HOME/quiddity-ref}
here=$(cd "$(dirname "$0")" && pwd)
root=$(cd "$here/../.." && pwd)
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT

clang -std=c11 -g -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX -w \
  -I "$ref/intest/Tangled" -o "$work/probe" "$here/probe.c" -lm -pthread

references="$root/tests/Quiddity.Intest.Tests/Data/references"
rm -rf "$references"
python3 "$here/inputs.py" "$work/inputs" "$references"
"$work/probe" "$work/inputs/list.txt"
echo "capture.sh: $(ls "$references" | wc -l) references"
