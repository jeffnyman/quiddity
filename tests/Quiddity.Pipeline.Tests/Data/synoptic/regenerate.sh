# Regenerates the data for SynopticTests on Linux, with the reference build at
# ~/quiddity-ref.
# Usage: bash regenerate.sh [WORK]   (run from this directory)
set -e
HERE=$(pwd); R=~/quiddity-ref/inform; W=${1:-$HOME/synoptic-work}; mkdir -p $W
for s in synoptic economy; do
  # Compile the story with the reference inform7, keeping its tree as it is when
  # code generation begins (after "read <- *in", before linking), as binary Inter.
  # The story is named by a path relative to the reference checkout, since it is recorded
  # in the tree.
  cp $R/inform7/Internal/Pipelines/*.interpipeline $W/
  cp $s.txt $W/$s.txt
  STORY=$(realpath --relative-to=$R $W/$s.txt)
  printf 'read <- *in\ngenerate binary -> *pre\nrun pipeline assimilate\nrun pipeline link\nrun pipeline optimise\ngenerate -> *out\n' > $W/capture.interpipeline
  (cd $R && inform7/Tangled/inform7 -internal inform7/Internal -format=Inform6/32 \
    -source $STORY -pipeline-file $W/capture.interpipeline \
    -variable "*pre=$W/$s.interb" -o $W/$s.inf > $W/$s-i7.txt 2>&1)
  gzip -9 -n -c $W/$s.interb > $HERE/$s.interb.gz
  # Run link.interpipeline on it with the reference inter, and record the outputs' hashes.
  (cd $R && inter/Tangled/inter -architecture 32 -variable "*in=$W/$s.interb" \
    -variable "*out1=$W/$s-1.intert" -variable "*out2=$W/$s-2.intert" -variable "*out3=$W/$s-3.intert" \
    -pipeline-file $HERE/link.interpipeline > $W/$s-console.txt 2>&1)
  test ! -s $W/$s-console.txt
  (cd $W && sha256sum $s-1.intert $s-2.intert $s-3.intert) > $HERE/$s.sha256
done
# The text-literal probe, compiled against the oracle's inter split with clang (with
# inter's main renamed: objcopy --redefine-sym main=inter_main main.o); OBJECTS names
# the directory holding those objects.
OBJECTS=${OBJECTS:-$HOME/clangprobe/inter}
clang -std=c11 -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX -DSUPPRESS_MAIN -w \
  -I ../../../../oracle/inter -c -o $W/text-probe.o text-probe.c
clang -o $W/text-probe $W/text-probe.o $OBJECTS/*.o -lm -pthread
$W/text-probe > text.intert
