# C Generation Data

Reference outputs for `CGeneration`, recorded with the reference build (see the project's notes on the reference build in WSL).

- `toys/NAME.c`: the output of the reference `inter` for upstream's `inter/Tests/Toys/NAME.intert` with the C recipe, run from the Inform repository's root:

  ```
  inter/Tangled/inter -architecture 32d -variable *in=inter/Tests/Toys/NAME.intert -variable *out=NAME.c -pipeline-file inter/Tests/Toys/_Pipelines/toy_c.interpipeline
  ```

- `toys/NAME-assimilated.intert`: the same toy after the stages of `toy_c.interpipeline` which come before code generation, written as text by the reference `inter` (`read <- *in`, `parse-insertions`, `resolve-conditional-compilation`, `compile-splats`, `detect-indirect-calls`, `generate text -> *out`, with `-architecture 32d`). Running `toys/generate-c.interpipeline` on it with the reference `inter` gives `toys/NAME.c` exactly, so it tests the C generator alone.
- `stories/NAME.txt`: the source of a story, from upstream's `inform7/Tests/Test Cases` with the intest annotations stripped.
- `stories/NAME.intert.gz`: the final Inter tree of that story, written by the reference `inform7` compiling to C:

  ```
  inform7/Tangled/inform7 -internal inform7/Internal -format=FORMAT -source NAME.txt -variable *tout=NAME.intert -o NAME.i7.c
  ```

  `DictionaryResolution-C` uses the format `C`, and `Unrandom-C` uses `C/no-main/symbols-header`. The story source paths recorded in the trees are those of the recording, `/tmp/cref/stories/NAME.txt`.
- `stories/NAME.c.sha256`: the SHA-256 digest of the C which the reference `inter` generates from that tree, `inter -format=FORMAT NAME.intert -o NAME.c` (about 10 MB each, so only the digest is kept). `story.c.sha256` is the same for `../story/story.intert.gz` (a tree compiled for Inform 6) in the format `C`.
- `stories/Unrandom-C.symbols.h.gz`: the symbols header, `inform7_symbols.h`, which the format option `symbols-header` makes the reference `inter` write beside the C file.
