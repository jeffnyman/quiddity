#!/bin/bash
# Records the inputs and outputs of inblorb in the reference build, for the cases
# in tests/GoldenMaster/inblorb/Test Cases and tests/Quiddity.Inblorb.Tests/Data/extra,
# following upstream's recipe (inblorb/Tests/inblorb.intest): inform7 -release
# makes the project's Release.blurb, inform6 makes the story file, and inblorb runs
# with -fixtime on them. Run in Linux, with the reference build at ~/quiddity-ref:
#   capture.sh <repository> [case ...]
# Each case is recorded in Data/cases/CASE: input.zip holds the project and materials as
# inblorb found them (and predecessor, if present, names a blorb from a first run which
# was put in place before the run recorded); stdout.txt, stderr.txt and exit hold what it printed and returned;
# outputs.txt lists the SHA-256 of each file it wrote or changed. In all of these the
# path of the work folder is replaced by @WORK@.
set -euo pipefail
REPO=$1; shift
REF=~/quiddity-ref
INFORM=$REF/inform
DATA=$REPO/tests/Quiddity.Inblorb.Tests/Data
CASES="$REPO/tests/GoldenMaster/inblorb/Test Cases"
EXTRA=$DATA/extra
SAMPLES=$REF/intest/Workspace/Samples
I7=$INFORM/inform7/Tangled/inform7
I6=$INFORM/inform6/Tangled/inform6
INBLORB=$INFORM/inblorb/Tangled/inblorb

capture() {
  local CASE=$1 SRC=$2
  local W=/tmp/qblorb/$CASE
  local OUT=$DATA/cases/$CASE
  rm -rf "$W" "$OUT"; mkdir -p "$W/Example.inform/Source" "$W/Example.materials" "$OUT"
  local VM=G FORMAT=ulx I6OPTIONS='-kE2~S~DwG' BLORBEXT=gblorb
  case "$CASE" in *-Z) VM=Z FORMAT=z8 I6OPTIONS='-kE2~S~Dwv8' BLORBEXT=zblorb;; esac
  cp "$SRC" "$W/Example.inform/Source/story.ni"
  printf "00000000-0000-0000-0000-000000000000" > "$W/Example.inform/uuid.txt"
  if [ "$CASE" = Audiovisual ] || [ "$CASE" = Quixe ]; then
    cp "$SAMPLES/Cover.png" "$SAMPLES/Small Cover.png" "$W/Example.materials/"
    mkdir -p "$W/Example.materials/Figures" "$W/Example.materials/Sounds"
    cp "$SAMPLES/Shuttle.jpg" "$SAMPLES/Triangle.png" "$W/Example.materials/Figures/"
    cp "$SAMPLES/Bach.ogg" "$SAMPLES/Passacaglia.mid" "$SAMPLES/Powermac.aiff" "$W/Example.materials/Sounds/"
  fi
  if [ -d "$EXTRA/$CASE.materials" ]; then cp -r "$EXTRA/$CASE.materials/." "$W/Example.materials/"; fi
  if [ -d "$EXTRA/$CASE.inform" ]; then cp -r "$EXTRA/$CASE.inform/." "$W/Example.inform/"; fi
  cd "$INFORM"
  case "$SRC" in
    *.blurb)
      # A hand-written blurb file, with @WORK@ for the work folder: no compilation.
      rm -rf "$W/Example.inform/Source" "$W/Example.inform/uuid.txt"
      mkdir -p "$W/Example.materials/Release"
      sed "s#@WORK@#$W#g" "$SRC" > "$W/Example.inform/Release.blurb";;
    *)
      "$I7" -fixtime -release -format=$FORMAT -no-progress -no-index -rng -sigils -log nothing \
        -external inblorb/Tests -internal inform7/Internal -project "$W/Example.inform" \
        > "$W/i7.txt" 2>&1 || { echo "$CASE: inform7 failed"; cat "$W/i7.txt"; return 1; }
      "$I6" $I6OPTIONS "$W/Example.inform/Build/auto.inf" "$W/Example.inform/Build/output.$FORMAT" \
        > "$W/i6.txt" 2>&1 || { echo "$CASE: inform6 failed"; cat "$W/i6.txt"; return 1; };;
  esac
  # Any further options for inblorb (such as -verbose) are given before -fixtime.
  local OPTIONS=""
  if [ -f "$EXTRA/$CASE.options" ]; then OPTIONS=$(cat "$EXTRA/$CASE.options"); cp "$EXTRA/$CASE.options" "$OUT/options"; fi
  rm -f "$W/i7.txt" "$W/i6.txt" "$W/Example.inform/Build/auto.inf" "$W/Example.inform/Build/Problems.html"
  rm -rf "$W/Example.inform/Index"
  # Only the Inform application reads these; .gitignore would also hide the data from git.
  find "$W" \( -name .gitignore -o -name manifest.plist \) -delete
  local BLURB="$W/Example.inform/Release.blurb" BLORB="$W/Example.inform/Build/output.$BLORBEXT"
  # A release with an interpreter encodes the blorb file which the Inform application
  # copies into the release folder after each release; as for a second release, the
  # blorb from a first run of inblorb is put there before the run recorded.
  local PRE=""
  if grep -q '^interpreter ' "$BLURB"; then
    rm -rf "$W.pristine"; cp -a "$W" "$W.pristine"
    "$INBLORB" $OPTIONS -fixtime "$BLURB" "$BLORB" > "$W.first" 2>&1 || true
    local TO; TO=$(sed -n 's/^Copy blorb to: \[\[\(.*\)\]\]$/\1/p' "$W.first")
    cp "$BLORB" "$W.blorb"
    rm -rf "$W"; mv "$W.pristine" "$W"
    cp "$W.blorb" "$TO"; rm -f "$W.blorb" "$W.first"
    PRE="./${TO#"$W"/}"
    echo "$PRE" > "$OUT/predecessor"
  fi
  # The input: everything in the work folder as inblorb finds it, stored as a zip (with
  # its folders, and with a fixed date), except for a blorb put in place as above, which
  # the tests make again in the same way.
  (cd "$W" && find . -type f | sort) > "$W.inputs"
  (cd "$W" && xargs -d '\n' sha256sum < "$W.inputs") > "$W.before"
  (cd "$W" && python3 - "$OUT/input.zip" "$PRE" <<'PY'
import os, sys, zipfile
out, pre = sys.argv[1], sys.argv[2]
with zipfile.ZipFile(out, 'w', zipfile.ZIP_DEFLATED) as z:
    for root, dirs, files in os.walk('.'):
        dirs.sort()
        rel = os.path.relpath(root, '.')
        if rel != '.':
            z.writestr(zipfile.ZipInfo(rel + '/', (1980, 1, 1, 0, 0, 0)), b'')
        for f in sorted(files):
            path = os.path.join(root, f)
            if path == pre: continue
            info = zipfile.ZipInfo(os.path.normpath(path), (1980, 1, 1, 0, 0, 0))
            info.compress_type = zipfile.ZIP_DEFLATED
            z.writestr(info, open(path, 'rb').read())
PY
  )
  local CODE=0
  "$INBLORB" $OPTIONS -fixtime "$BLURB" "$BLORB" > "$W.stdout" 2> "$W.stderr" || CODE=$?
  echo "$CODE" > "$OUT/exit"
  sed "s#$W#@WORK@#g" "$W.stdout" > "$OUT/stdout.txt"
  sed "s#$W#@WORK@#g" "$W.stderr" > "$OUT/stderr.txt"
  # Files inblorb wrote or changed, text normalized as above before hashing.
  (cd "$W" && find . -type f | sort | while IFS= read -r f; do
     h=$(sha256sum "$f" | cut -d' ' -f1)
     if grep -qxF "$h  $f" "$W.before"; then continue; fi
     case "$f" in
       *.html|*.htm|*.txt|*.js|*.css|*.xml|*.json|*.blurb|*.iFiction)
         h=$(sed "s#$W#@WORK@#g" "$f" | sha256sum | cut -d' ' -f1);;
     esac
     echo "$h  $f"
   done) > "$OUT/outputs.txt"
  echo "$CASE: exit $CODE, $(wc -l < "$OUT/outputs.txt") output file(s)"
}

if [ $# -eq 0 ]; then
  set --
  for f in "$CASES"/*.txt; do set -- "$@" "$(basename "$f" .txt)"; done
  for f in "$EXTRA"/*.txt; do [ -e "$f" ] && set -- "$@" "$(basename "$f" .txt)"; done
  for f in "$EXTRA"/*.blurb; do [ -e "$f" ] && set -- "$@" "$(basename "$f" .blurb)"; done
fi
for CASE in "$@"; do
  if [ -f "$CASES/$CASE.txt" ]; then capture "$CASE" "$CASES/$CASE.txt"
  elif [ -f "$EXTRA/$CASE.blurb" ]; then capture "$CASE" "$EXTRA/$CASE.blurb"
  else capture "$CASE" "$EXTRA/$CASE.txt"; fi
done
