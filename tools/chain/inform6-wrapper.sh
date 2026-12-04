#!/bin/bash
# Stands in for the reference inform6 when capture-chain.sh records the whole
# chain, reproducing two ways Quiddity deliberately differs (see
# CHANGES-FROM-UPSTREAM.md):
# - Upstream's inbuild gives Inform 6 the Z-machine's file extension as a switch
#   (for example -kE2Swz8, which Inform 6 reads as -z and an unknown -8);
#   Quiddity's gives the version (-kE2Swv8). The first argument is corrected so.
# - Quiddity has Inform 6 write its debugging information (gameinfo.dbg) beside the
#   story file, in the project's Build folder, rather than in the working directory.
# Then runs the reference inform6, at $REFERENCE/inform6/Tangled.
first=$1; shift
output="${*: -1}"
exec "$REFERENCE/inform6/Tangled/inform6" "$(printf '%s' "$first" | sed 's/w\(z\)\([0-9]\)$/wv\2/')" \
  "+debugging_name=$(dirname "$output")/gameinfo.dbg" "$@"
