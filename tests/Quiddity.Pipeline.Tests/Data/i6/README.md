# Inform 6 Generation Data

Reference outputs for `Inform6Generation`, recorded with the reference build (see the project's notes on the reference build in WSL).

- `toys/NAME.inf`: the output of the reference `inter` for upstream's `inter/Tests/Toys/NAME.intert` with the Inform 6 recipe, run from the Inform repository's root:

  ```
  inter/Tangled/inter -architecture 32d -variable *in=inter/Tests/Toys/NAME.intert -variable *out=NAME.inf -pipeline-file inter/Tests/Toys/_Pipelines/toy_i6.interpipeline
  ```

- `stories/NAME.txt`: the source of a story, from upstream's `inform7/Tests` with the intest annotations stripped: `probe16d` is `Test Cases/C5LiteralsWithQuotes`, `unicode32d` is `Test Cases/UnicodeTopics-G`, `basic16` is `Test Basic/BIP-Activities` (compiled with `-basic`), `dialogue32` is `Test Cases/Dialogue`, and `extras32` is written for these tests, to exercise box quotations and the escapes in printed text.
- `stories/NAME.intert.gz`: the final Inter tree of that story, written by the reference `inform7`:

  ```
  inform7/Tangled/inform7 -internal inform7/Internal -format=FORMAT [-basic] -source NAME.txt -variable *tout=NAME.intert -o NAME.i7.inf
  ```

- `stories/NAME.inf.gz`: the Inform 6 which the reference `inter` generates from that tree, `inter -format=FORMAT NAME.intert -o NAME.inf`, with the format given in the test. (This is not quite what `inform7` writes itself: writing a tree as text and reading it back loses the translated names of some instances.) `story.inf.gz` is the same for `../story/story.intert.gz`, in the format `Inform6/32`.

Story source paths recorded in the trees (in `#OrigSource` directives) are those of the recording, `/tmp/i6ref/stories/NAME.txt`.
