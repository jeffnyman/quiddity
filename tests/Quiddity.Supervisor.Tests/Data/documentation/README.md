# Documentation Test Data

Inputs and expected outputs for `DocumentationTests`, which checks supervisor Chapter 7 (documentation, the extension website, the installer and stand-alone Markdown pages) against the reference build's `inbuild`.

- `cases.txt` lists documentation-set and Markdown cases, run on the hand-made inputs in `sets/`. `record-cases.sh` records their expected outputs.
- `extensions.txt` lists the extensions documented with `-document`, and `installer-steps.txt` the installer, uninstaller and moderniser steps run in order on one project. `record-extensions.sh` records both.
- `Ext/` is a byte-for-byte copy of Inform's `inform7/Tests/Extensions` at the Inform reference commit (copyright of their authors, as upstream distributes them). The tests also use it as a legacy external area, and use `inbuild`'s Zoo from `tests/GoldenMaster/inbuild`.
- `resources.txt` lists the runs which make the Inform apps' own pages from the snapshot's `upstream/resources`, as upstream's makefile makes them: the manuals, the Outcome Pages, and the Advice pages for each platform. `record-resources.sh` records them in `expected/resources/`.

Expected outputs are the transcript of each run (`NAME.txt`, standard output and standard error, then the exit code) and a SHA-256 manifest of the files it writes (`NAME.sha256`). When a test fails, the actual outputs are written to `quiddity-documentation-actual` in the temporary folder.

Upstream reads the examples of a documentation set in the order the file system lists them, which decides their numbering; Quiddity reads them in code-point order. The recording scripts therefore run the reference with `sortdir.c`, a `readdir` shim (loaded with `LD_PRELOAD`) that lists every directory in that order.
