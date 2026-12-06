#!/bin/bash
# Records what the reference build's inform7 makes of the compiler's test corpora, in the
# formats the tests in tests/Quiddity.Compiler.Tests read (see each class there):
#
#   problems    inform7/Tests/Test Problems, with -require-problem     -> problems/
#   compiles    inform7/Tests/Test Basic and Test Cases, compiled for
#               32-bit Inform 6, then those whose For: asks for the
#               Z-machine or C, compiled again in that format          -> compiles/{basic,cases}{,-fmt}/
#   examples    resources/Documentation/Examples, extracted by intest  -> examples/
#   index       the sample of cases in Data/index, with the index      -> index/{basic,cases}/
#   internals   inform7/Tests/Test Internals, with -test-output        -> internals/
#
#   tools/compiler/capture.sh <reference-inform> <out-dir> [corpus ...]
#
# <reference-inform> is the reference build's inform repository (inform7/Tangled/inform7
# built, and intest beside it as ../intest, or as $INTEST). Every corpus is recorded if
# none is named. Writes <out-dir> laid out as tests/Quiddity.Compiler.Tests/Data, so that
# it can be compared with that or copied over it; and, for compiles, the auto.inf files
# for tools/inform6/capture-auto.sh in <out-dir>/auto/G (32-bit, for Glulx) and
# <out-dir>/auto/Z (16-bit, for the Z-machine). Run in Linux; $JOBS cases run at once (4
# by default).
#
# Each case is compiled from <reference-inform>, as /tmp/qcase/CASE/Example.inform with a
# fixed uuid.txt; paths in the index's Headings.xml and Release.blurb record that, and
# the tests replace their own project's directory by it. The kits of the test corpus's
# extensions (CMYKColoursKit and the others) are built by the first case to use each, and
# that case alone prints "(Building ...)": so compiles first deletes those kits'
# binaries, then runs the cases which include those extensions one at a time, in order
# of name, before the rest. The other corpora build the kits first, if they are missing,
# by the same cases, and discard what those print.
set -euo pipefail
REPO=$(cd "$(dirname "$0")/../.." && pwd)
R=$(cd "$1" && pwd)
mkdir -p "$2"; OUT=$(cd "$2" && pwd)
shift 2
CORPORA=${*:-problems compiles examples index internals}
INTEST=${INTEST:-$R/../intest/Tangled/intest}
JOBS=${JOBS:-4}
export R OUT INTEST
cd "$R"

UUID=D3A3A3B6-1C51-4E2A-9F0E-6A4C5B7D8E9F
COMMON="-no-progress -no-resource-checking -fixtime -rng -sigils -internal inform7/Internal -external inform7/Tests"
export UUID COMMON

# Makes the project for a case in its work directory W (/tmp/qcase/CASE), as
# W/Example.inform, with the story read from stdin
project() {
  rm -rf "$1"; mkdir -p "$1/Example.inform/Source" "$1/Example.inform/Build"
  cat > "$1/Example.inform/Source/story.ni"
  echo "$UUID" > "$1/Example.inform/uuid.txt"
}
# The story of a test case: what follows its first blank line
story() { awk 'body{print;next} /^$/{body=1}' "$1"; }
basic() { grep -q -i "^Language: *Basic" "$1" && echo -basic || true; }
# The format a test case's For: line asks for, its first paragraph being its header
format_for() {
  case "$(awk '/^$/{exit} /^For:/{sub(/^For: */,""); print}' "$1")" in
    Z-Machine) echo Inform6/16/no-orig-source-directives;;
    C) echo C;;
    *) echo Inform6/32/no-orig-source-directives;;
  esac
}
hash_or_none() { if [ -f "$1" ]; then sha256sum "$1" | cut -d' ' -f1; else echo none; fi; }
export -f project story basic format_for hash_or_none

problems_one() {
  local CASE=$1 F="inform7/Tests/Test Problems/$1.txt" X W
  W=/tmp/qcase/$CASE; story "$F" | project "$W"
  set +e
  timeout 120 inform7/Tangled/inform7 -format=Inform6/32/no-orig-source-directives $COMMON -no-index \
    $(basic "$F") -require-problem "$CASE" -project "$W/Example.inform" > "$W/o.txt" 2> "$W/e.txt"
  X=$?; set -e
  { cat "$W/o.txt"; echo "--- stderr"; cat "$W/e.txt"; echo "--- exit $X"; echo "--- last phase"
    grep "^Phase " "$W/Example.inform/Build/Debug log.txt" 2>/dev/null | tail -1 || true; } > "$OUT/problems/$CASE.txt"
  rm -rf "$W"
}

# A case of Test Basic or Test Cases, compiled for 32-bit Inform 6 (SET basic or cases), or
# in the format its For: asks for (SET basic-fmt or cases-fmt, only if that is not 32-bit)
compiles_one() {
  local DIR=$1 CASE=$2 SET=$3 F="inform7/Tests/$1/$2.txt" FMT=Inform6/32/no-orig-source-directives X W A H
  if [[ $SET == *-fmt ]]; then
    FMT=$(format_for "$F")
    [ "$FMT" = Inform6/32/no-orig-source-directives ] && return 0
  fi
  W=/tmp/qcase/$CASE; story "$F" | project "$W"
  set +e
  timeout 300 inform7/Tangled/inform7 -format=$FMT $COMMON -no-index $(basic "$F") \
    -project "$W/Example.inform" > "$W/o.txt" 2> "$W/e.txt"
  X=$?; set -e
  A=$W/Example.inform/Build/auto.inf; H=$(hash_or_none "$A")
  if [ -f "$A" ]; then
    case $FMT in
      Inform6/32/*) mkdir -p "$OUT/auto/G/$SET"; cp "$A" "$OUT/auto/G/$SET/$CASE.inf";;
      Inform6/16/*) mkdir -p "$OUT/auto/Z/$SET"; cp "$A" "$OUT/auto/Z/$SET/$CASE.inf";;
    esac
  fi
  mkdir -p "$OUT/compiles/$SET"
  { [[ $SET == *-fmt ]] && echo "--- format $FMT"; cat "$W/o.txt"; echo "--- stderr"; cat "$W/e.txt"
    echo "--- exit $X"; echo "--- auto.inf sha256 $H"; } > "$OUT/compiles/$SET/$CASE.txt"
  rm -rf "$W"
}

# An example of the documentation, extracted as upstream's intest extracts it, in the
# format its first For: asks for (Glulx by default)
examples_one() {
  local CASE=$1 F="resources/Documentation/Examples/$1.txt" FOR FMT IX X SH W A H
  W=/tmp/qcase/$CASE; : | project "$W"
  set +e
  "$INTEST" inform7 -source "$CASE" > "$W/Example.inform/Source/story.ni" 2> "$W/ie.txt"
  IX=$?; set -e
  SH=$(sha256sum "$W/Example.inform/Source/story.ni" | cut -d' ' -f1)
  FOR=$(awk '/^\t\{\*\}/{exit} /^For:/{sub(/^For: */,""); sub(/ *$/,""); print; exit}' "$F")
  [ -z "$FOR" ] && FOR=Glulx
  case "$FOR" in
    Z-Machine) FMT=Inform6/16/no-orig-source-directives;;
    Glulx) FMT=Inform6/32/no-orig-source-directives;;
    C) FMT=C;;
    *) FMT=$FOR;;
  esac
  if [ "$FOR" = Untestable ] || [ ! -s "$W/Example.inform/Source/story.ni" ]; then
    { echo "--- untestable for $FOR intest-exit $IX"; echo "--- story.ni sha256 $SH"; } > "$OUT/examples/$CASE.txt"
    rm -rf "$W"; return 0
  fi
  set +e
  timeout 300 inform7/Tangled/inform7 -format=$FMT $COMMON -no-index -project "$W/Example.inform" > "$W/o.txt" 2> "$W/e.txt"
  X=$?; set -e
  A=$W/Example.inform/Build/auto.inf; H=$(hash_or_none "$A")
  { echo "--- format $FMT"; echo "--- story.ni sha256 $SH"; cat "$W/o.txt"; echo "--- stderr"; cat "$W/e.txt"
    echo "--- exit $X"; echo "--- auto.inf sha256 $H"; } > "$OUT/examples/$CASE.txt"
  rm -rf "$W"
}

# A case compiled with the index written; every file it makes in the project is hashed
index_one() {
  local DIR=$1 CASE=$2 SET=$3 F="inform7/Tests/$1/$2.txt" FMT X W
  FMT=$(format_for "$F")
  W=/tmp/qcase/$CASE; story "$F" | project "$W"
  set +e
  timeout 300 inform7/Tangled/inform7 $(basic "$F") -format=$FMT $COMMON -log nothing \
    -project "$W/Example.inform" > "$W/o.txt" 2> "$W/e.txt"
  X=$?; set -e
  mkdir -p "$OUT/index/$SET"
  { echo "--- format $FMT"; cat "$W/o.txt"; echo "--- stderr"; cat "$W/e.txt"; echo "--- exit $X"; echo "--- files"
    (cd "$W/Example.inform" && find . -type f ! -path "./Source/*" ! -name uuid.txt | LC_ALL=C sort |
      while read -r f; do echo "$(sha256sum "$f" | cut -d' ' -f1) ${f#./}"; done); } > "$OUT/index/$SET/$CASE.txt"
  rm -rf "$W"
}

internals_one() {
  local CASE=$1 F="inform7/Tests/Test Internals/$1.txt" X W
  W=/tmp/qcase/$CASE; story "$F" | project "$W"
  set +e
  timeout 300 inform7/Tangled/inform7 $(basic "$F") -format=Inform6/32/no-orig-source-directives $COMMON -no-index \
    -project "$W/Example.inform" -test-output "$W/actual.txt" > "$W/o.txt" 2> "$W/e.txt"
  X=$?; set -e
  { cat "$W/o.txt"; echo "--- stderr"; cat "$W/e.txt"; echo "--- exit $X"; echo "--- test output"
    [ -f "$W/actual.txt" ] && cat "$W/actual.txt"; true; } > "$OUT/internals/$CASE.txt"
  rm -rf "$W"
}
export -f problems_one compiles_one examples_one index_one internals_one

# The names of the cases in a directory of upstream's tests, in order, less blessed outputs
cases_in() { ls "$1" | grep '\.txt$' | grep -v -- '--I\.txt$' | sed 's/\.txt$//' | LC_ALL=C sort; }

# The cases of Test Basic and Test Cases which include an extension of the test corpus
# carrying a kit, as "DIR|CASE"
kit_cases() {
  local kit ext title author dir
  for kit in inform7/Tests/Extensions/*/*.i7xd/Materials/Inter/*/kit_metadata.json; do
    [ -e "$kit" ] || continue
    ext=${kit%/Materials/*}; title=$(basename "$ext" .i7xd); title=${title%-v*}
    author=$(basename "$(dirname "$ext")")
    for dir in "Test Basic" "Test Cases"; do
      grep -l -i -F "Include $title by $author" "inform7/Tests/$dir"/*.txt 2>/dev/null |
        grep -v -- '--I\.txt$' | sed "s|^inform7/Tests/$dir/\(.*\)\.txt$|$dir\|\1|" || true
    done
  done | LC_ALL=C sort -u
}
kit_binaries() { find inform7/Tests/Extensions -path '*/Materials/Inter/*/arch-*.interb' "$@"; }

# Runs the kit cases one at a time, recording them (as compiles does) or not
run_kit_cases() {
  local line dir case set
  kit_cases | while IFS='|' read -r dir case; do
    set=cases; [ "$dir" = "Test Basic" ] && set=basic
    if [ "$1" = record ]; then compiles_one "$dir" "$case" "$set"
    else OUT=$(mktemp -d) compiles_one "$dir" "$case" "$set"; fi
  done
}
ensure_kits() {
  if [ -z "$(kit_binaries -print -quit)" ]; then echo "capture: building the test corpus's kits"; run_kit_cases discard; fi
}

for corpus in $CORPORA; do
  start=$SECONDS
  case $corpus in
    problems)
      ensure_kits
      rm -rf "$OUT/problems"; mkdir -p "$OUT/problems"
      cases_in "inform7/Tests/Test Problems" | xargs -P "$JOBS" -I{} bash -c 'problems_one "$1"' _ {}
      ;;
    compiles)
      rm -rf "$OUT/compiles" "$OUT/auto"
      kit_binaries -delete
      run_kit_cases record
      kits=$(kit_cases)
      for pass in "" -fmt; do
        for dir in "Test Basic" "Test Cases"; do
          set=cases; [ "$dir" = "Test Basic" ] && set=basic
          cases_in "inform7/Tests/$dir" | while read -r case; do
            if [ -z "$pass" ] && grep -qxF "$dir|$case" <<< "$kits"; then continue; fi
            printf '%s\n' "$case"
          done | xargs -P "$JOBS" -I{} bash -c 'compiles_one "$1" "$2" "$3"' _ "$dir" {} "$set$pass"
        done
      done
      ;;
    examples)
      ensure_kits
      rm -rf "$OUT/examples"; mkdir -p "$OUT/examples"
      ls resources/Documentation/Examples | grep '\.txt$' | grep -v -- '--' | sed 's/\.txt$//' |
        xargs -P "$JOBS" -I{} bash -c 'examples_one "$1"' _ {}
      ;;
    index)
      ensure_kits
      rm -rf "$OUT/index"
      for set in basic cases; do
        dir="Test Cases"; [ $set = basic ] && dir="Test Basic"
        ls "$REPO/tests/Quiddity.Compiler.Tests/Data/index/$set" | sed 's/\.txt$//' |
          xargs -P "$JOBS" -I{} bash -c 'index_one "$1" "$2" "$3"' _ "$dir" {} $set
      done
      ;;
    internals)
      ensure_kits
      rm -rf "$OUT/internals"; mkdir -p "$OUT/internals"
      cases_in "inform7/Tests/Test Internals" | xargs -P "$JOBS" -I{} bash -c 'internals_one "$1"' _ {}
      ;;
    *) echo "capture: unknown corpus $corpus" >&2; exit 2;;
  esac
  echo "capture: $corpus in $(( (SECONDS - start) / 60 ))m $(( (SECONDS - start) % 60 ))s"
done
