#!/bin/bash
# Records what the reference build's inbuild prints when it builds the standard kits,
# as upstream/stage.sh builds them, and the sizes and SHA-256 hashes of the 24 kit
# files it makes. Usage, on Linux:
#   bash record.sh PATH/TO/inform
# The build runs in a scratch directory holding inform7/Internal (upstream's
# resources, with the English Preform grammar installed) and bin/inter (the reference
# inter), once for each of the three extensions holding kits.
set -u
INFORM="$1"
HERE="$(cd "$(dirname "$0")" && pwd)"
REPO="$(cd "$HERE/../../../.." && pwd)"
WORK="$(mktemp -d)"
mkdir -p "$WORK/inform7" "$WORK/bin"
cp -R "$REPO/upstream/Internal" "$WORK/inform7/Internal"
cp "$REPO/upstream/src/inform7/Syntax.preform" \
  "$WORK/inform7/Internal/Extensions/Graham Nelson/English Language.i7xd/Materials/Languages/English/Syntax.preform"
ln -s "$INFORM/inter/Tangled/inter" "$WORK/bin/inter"
for ext in "Standard Rules" "Basic Inform" "English Language"; do
  out="$HERE/build-$(echo "$ext" | tr ' ' '-').txt"
  (cd "$WORK" && "$INFORM/inbuild/Tangled/inbuild" -tools bin -internal inform7/Internal \
    -build -contents-of "inform7/Internal/Extensions/Graham Nelson/$ext.i7xd/Materials/Inter") \
    > "$WORK/stdout" 2> "$WORK/stderr"
  code=$?
  { echo "--- stdout"; cat "$WORK/stdout"; echo "--- stderr"; cat "$WORK/stderr"; echo "exit $code"; } > "$out"
done
(cd "$WORK/inform7/Internal/Extensions/Graham Nelson" && find . -name '*.interb' | LC_ALL=C sort | while IFS= read -r f; do
  kit="$(basename "$(dirname "$f")")"; arch="$(basename "$f" .interb)"
  printf '%s-%s\t%s\t%s\n' "$kit" "$arch" "$(stat -c %s "$f")" "$(sha256sum < "$f" | cut -d' ' -f1)"
done) > "$HERE/kits.tsv"
rm -rf "$WORK"
