#!/usr/bin/env bash
# A quick check of the compiler: runs a sample of its suite (tests/Quiddity.Compiler.Tests),
# one case in every N of each corpus (compiles, problems, documentation examples, index, playthroughs,
# internals), and all of its other tests, in Release as continuous integration does. A change
# which breaks the compiler almost always breaks many stories, so a sample finds most
# breakages in minutes; continuous integration runs every case on every pull request.
#
#   tools/test-compiler-sample.sh [N] [K]
#
# N is 10 by default. K, from 1 to N, picks which case in every N is run: by default it is
# taken from the commit checked out, so that successive commits are checked against
# different samples, while the same commit is always checked against the same one.
# This uses the variable QUIDDITY_TEST_SHARD (see tests/Quiddity.Compiler.Tests/Shards.cs).
set -euo pipefail
cd "$(git rev-parse --show-toplevel)"
n=${1:-10}
if [ -n "${2:-}" ]; then
  k=$2
else
  k=$(( 16#$(git rev-parse --short=7 HEAD) % n + 1 ))
fi
echo "test-compiler-sample: case $k in every $n (to run this sample again: tools/test-compiler-sample.sh $n $k)"
start=$SECONDS
dotnet build tests/Quiddity.Compiler.Tests -c Release -nologo -v q
QUIDDITY_TEST_SHARD="$k/$n" dotnet test tests/Quiddity.Compiler.Tests -c Release --no-build -nologo
echo "test-compiler-sample: passed in $(( (SECONDS - start) / 60 ))m $(( (SECONDS - start) % 60 ))s"
