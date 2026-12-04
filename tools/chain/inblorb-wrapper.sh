#!/bin/bash
# Stands in for the reference inblorb when capture-chain.sh records the whole
# chain. Upstream's inblorb announces where the Blorb file should be copied
# ("Copy blorb to: [[...]]") and leaves the copy to the Inform application, though
# the release may need it there at once (an in-browser interpreter encodes it);
# Quiddity's makes the copy itself. This runs the reference inblorb (at
# $REFERENCE/inblorb/Tangled) once to learn where, makes the copy as the
# application would, then runs it again for the record.
inblorb="$REFERENCE/inblorb/Tangled/inblorb"
blorb="${*: -1}"
to=$("$inblorb" "$@" 2>/dev/null | sed -n 's/^Copy blorb to: \[\[\(.*\)\]\]$/\1/p')
if [ -n "$to" ] && [ -f "$blorb" ]; then
  mkdir -p "$(dirname "$to")"
  cp "$blorb" "$to"
fi
exec "$inblorb" "$@"
