#!/bin/bash
# Records the expected outputs of SourceTextProbeTests by running the probe (see
# sourcetext-probe.c for how to build it) on each case in cases.txt. Usage, on Linux:
#   bash record.sh PATH/TO/inbuild/Tangled/sourcetext-probe PATH/TO/quiddity
# The probe must be in a directory called Tangled, beside a copy of
# upstream/src/inbuild/Syntax.preform, since inbuild reads its Preform grammar from
# there (its installation being the directory above).
# Each case's standard output (inbuild's output, then the probe's dump) goes to
# expected/NAME.txt, and its standard error, then its exit code, to
# expected/NAME-err.txt, with the repository's path replaced by @ROOT; both are
# then compressed with gzip.
set -u
PROBE="$(realpath "$1")"
ROOT="$(realpath "$2")"
DATA="$ROOT/tests/Quiddity.Supervisor.Tests/Data/sourcetext"
GM="$ROOT/tests/GoldenMaster"
mkdir -p "$DATA/expected"
while IFS= read -r line; do
  case "$line" in ''|'#'*) continue ;; esac
  IFS=$'\t' read -r -a parts <<< "$line"
  name="${parts[0]}"
  source="${parts[1]}"
  full=""
  case "$name" in *+) name="${name%+}"; full=1 ;; esac
  W="$(mktemp -d)"
  mkdir -p "$W/inform7"
  ln -s "$ROOT/upstream/Internal" "$W/inform7/Internal"
  case "$source" in
    -) ;;
    bundle) cp -r "$DATA/bundles/." "$W/" ;;
    *) awk 'body { print; next } /^$/ { body = 1 }' "$GM/inform7/$source" > "$W/story.txt" ;;
  esac
  args=()
  for a in "${parts[@]:2}"; do
    a="${a//@E/$GM/inform7}"
    a="${a//@Z/$GM/inbuild/Zoo}"
    a="${a//@O/$DATA/options-nest}"
    args+=("$a")
  done
  if [ -n "$full" ]; then
    (cd "$W" && PROBE_FULL_TREES=1 "$PROBE" "${args[@]}") > "$W/out.txt" 2> "$W/err.txt"
  else
    (cd "$W" && "$PROBE" "${args[@]}") > "$W/out.txt" 2> "$W/err.txt"
  fi
  echo "exit $?" >> "$W/err.txt"
  sed "s#$ROOT#@ROOT#g" "$W/out.txt" > "$DATA/expected/$name.txt"
  sed "s#$ROOT#@ROOT#g" "$W/err.txt" > "$DATA/expected/$name-err.txt"
  gzip -nf9 "$DATA/expected/$name.txt" "$DATA/expected/$name-err.txt"
  rm -rf "$W"
done < "$DATA/cases.txt"
