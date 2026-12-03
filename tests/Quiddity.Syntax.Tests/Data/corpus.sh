#!/bin/bash
# Records the reference outputs for SentenceCorpusTests: upstream's syntax-test
# (-test-tree) run on every story in inform7/Tests (Test Cases, Test Problems and
# Test Basic, skipping blessed outputs) and on the sources of the built-in and test
# extensions, from the root of an Inform reference build.
#
# Usage: corpus.sh <inform-reference-build> <output-dir>
# Then set QUIDDITY_SYNTAX_CORPUS=<output-dir> and QUIDDITY_INFORM to the Inform
# repository (the same files) to run SentenceCorpusTests.WholeCorpus.
R=$1
O=$2
rm -rf "$O"; mkdir -p "$O"
cd "$R" || exit 1
n=0; failed=0
run() { # <input> <name>
  printf '%s\t%s\n' "$2" "$1" >> "$O/MANIFEST"
  services/syntax-test/Tangled/syntax-test -test-tree "$1" > "$O/$2.txt" 2>&1 || failed=$((failed+1))
  n=$((n+1))
}
for d in "Test Cases" "Test Problems" "Test Basic"; do
  for f in "inform7/Tests/$d"/*.txt; do
    b=$(basename "$f" .txt); case "$b" in *--*) continue;; esac
    run "$f" "$(echo "$d" | tr ' ' '_')__$b"
  done
done
while IFS= read -r f; do
  run "$f" "ext__$(echo "$f" | sed "s|.*Extensions/||; s|.*Zoo/||; s|Source/||; s|Sections/||; s|.i7xd||" | tr ' /' '_~')"
done < <(find inform7/Internal/Extensions inbuild/Tests/Zoo -name '*.i7x' -o -path '*Source*' -name '*.w' | sort)
echo "runs=$n failed=$failed"
