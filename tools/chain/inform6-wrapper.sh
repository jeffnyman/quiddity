#!/bin/bash
# Stands in for the reference inform6 when capture-chain.sh records the whole
# chain. Upstream's inbuild gives Inform 6 the Z-machine's file extension as a
# switch (for example -kE2Swz8, which Inform 6 reads as -z and an unknown -8);
# Quiddity's gives the version (-kE2Swv8). This corrects the first argument in
# the same way and runs the reference inform6, at $REFERENCE/inform6/Tangled.
first=$1; shift
exec "$REFERENCE/inform6/Tangled/inform6" "$(printf '%s' "$first" | sed 's/w\(z\)\([0-9]\)$/wv\2/')" "$@"
