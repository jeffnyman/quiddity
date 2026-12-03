#!/bin/bash
# Records the expected outputs of the command-line tests (cli-cases.txt) by running
# the reference build's inbuild in this directory. Usage, on Linux:
#   bash record-cli.sh PATH/TO/inform/inbuild/Tangled/inbuild
set -u
INBUILD="$1"
cd "$(dirname "$0")"
mkdir -p cli
while IFS= read -r line; do
  case "$line" in ''|'#'*) continue ;; esac
  IFS=$'\t' read -r -a parts <<< "$line"
  name="${parts[0]}"
  args=()
  for a in "${parts[@]:1}"; do
    case "$a" in @*) args+=("${a:1}") ;; *) args+=("$a") ;; esac
  done
  "$INBUILD" "${args[@]}" > "cli/$name.txt" 2>&1
  echo "exit $?" >> "cli/$name.txt"
done < cli-cases.txt
