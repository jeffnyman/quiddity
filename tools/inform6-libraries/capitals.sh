#!/usr/bin/env bash
# Gives an installed copy of the Inform 6 Library the capitalized names programs use for
# its files (English.h, Grammar.h, Parser.h, Verblib.h and VerbLib.h), as links to its
# lower-case files, as its README asks on systems whose files' names are case-sensitive,
# such as Linux. Not for Windows or macOS, where the links would point to themselves.
#
#   tools/inform6-libraries/capitals.sh DIR     DIR is an installed Inform6Libraries folder
set -euo pipefail
cd "$1/standard"
for name in English:english Grammar:grammar Parser:parser Verblib:verblib VerbLib:verblib; do
  ln -sf "${name#*:}.h" "${name%%:*}.h"
done
