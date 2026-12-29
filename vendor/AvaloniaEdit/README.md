# AvaloniaEdit

Cosm's editor is [AvaloniaEdit](https://github.com/AvaloniaUI/AvaloniaEdit), the Avalonia port of AvalonEdit. This folder holds a copy of it with changes that have been proposed upstream but not yet released, so that Cosm can use them now. When upstream releases them, Cosm can go back to the NuGet packages (`Avalonia.AvaloniaEdit` and `AvaloniaEdit.TextMate`) and this folder can be deleted.

AvaloniaEdit is published under the MIT License (`LICENSE`, kept here). Most of its files also carry the copyright of AvalonEdit, by AlphaSierraPapa for the SharpDevelop Team, under the same license.

## What's Here

`src/AvaloniaEdit` and `src/AvaloniaEdit.TextMate`, from upstream's `master` at `9eeba9b` ("Merge pull request #630 from pbednarcik/textmate-snapshot-removal"), with these open pull requests merged in this order:

| PR | Head | Change |
|---|---|---|
| [#647](https://github.com/AvaloniaUI/AvaloniaEdit/pull/647) | `6bd611f` | Indent wrapped lines as `WordWrapIndentation` and `InheritWordWrapIndentation` say |
| [#605](https://github.com/AvaloniaUI/AvaloniaEdit/pull/605) | `ee33106` | A configurable `CaretWidth` |
| [#602](https://github.com/AvaloniaUI/AvaloniaEdit/pull/602) | `0050511` | `TextEditor.LetterSpacing` |
| [#635](https://github.com/AvaloniaUI/AvaloniaEdit/pull/635) | `4209914` | Keep fold lines out of the folding markers |
| [#636](https://github.com/AvaloniaUI/AvaloniaEdit/pull/636) | `d1fdc9f` | `FoldingMargin.FoldingLineDashStyle` and `ShowFoldingLines` |
| [#637](https://github.com/AvaloniaUI/AvaloniaEdit/pull/637) | `0e5f463` | `FoldingMargin.FoldingMarkerSignBrush` |
| [#645](https://github.com/AvaloniaUI/AvaloniaEdit/pull/645) | `3137e63` | Dispose a visual line's text lines with it |
| [#643](https://github.com/AvaloniaUI/AvaloniaEdit/pull/643) | `0ee3b0f` | Dragging below the document no longer leaves the last line unselected |
| [#642](https://github.com/AvaloniaUI/AvaloniaEdit/pull/642) | `ea9a7be` | Better drawing of selections and the current line's highlight |
| [#632](https://github.com/AvaloniaUI/AvaloniaEdit/pull/632) | `bd5d503` | The B+ tree `HeightTree` |
| [#625](https://github.com/AvaloniaUI/AvaloniaEdit/pull/625) | `2e5d923` | The original file state stays an undo boundary |
| [#626](https://github.com/AvaloniaUI/AvaloniaEdit/pull/626) | `c11905e` | `MoveLinesUp`, `MoveLinesDown` and `DuplicateLines` commands |

Two merges met conflicts, each where two changes add lines at the same place, and both were resolved by keeping both sides:

- **#602**, in `Rendering/TextView.cs`: `master` had added a comment above `tabSize` in the paragraph properties, and #602 adds `letterSpacing = LetterSpacing` after it. Both are kept.
- **#637**, in `Folding/FoldingMargin.cs`, against #636: both subscribe a property's changes in the static constructor, and both add to `OnUpdateBrushes`. All the subscriptions are kept, and #637's loop invalidating each marker follows #636's `m.InvalidateVisual()`.

With Avalonia raised to 12.2.1, as Cosm uses, the result builds without warnings and passes all 594 of upstream's tests.

## What's Different

Only the build, so that it builds inside this repository:

- The two `.csproj` files are rewritten: built for `net10.0` only (upstream also builds `net8.0`), not strong-name signed, without upstream's packaging targets, and with package versions given in place (upstream keeps them in a `Directory.Packages.props`): Avalonia 12.2.1 and TextMateSharp 2.0.4.
- `vendor/Directory.Build.props` and `Directory.Build.targets` stand in for upstream's and for Quiddity's own, and `vendor/.editorconfig` keeps Quiddity's formatting and analyzers off the copy.
- Line endings are stored as LF, as for the rest of the repository.

Upstream's tests, demo and build scripts aren't copied.

## Updating

To take in upstream's later work, or a different set of pull requests:

1. Clone upstream, with `git submodule update --init` for its build files.
2. Check out the new base commit, and merge each pull request (`git fetch origin pull/N/head:prN`, then `git merge prN`), resolving any conflicts.
3. Raise Avalonia in its `Directory.Packages.props` to Cosm's version, then build and run `dotnet test test/AvaloniaEdit.Tests`.
4. Replace `src/AvaloniaEdit` and `src/AvaloniaEdit.TextMate` here with the result (`git archive HEAD src/AvaloniaEdit src/AvaloniaEdit.TextMate`), keeping this folder's two `.csproj` files, and update the table above.

Once a pull request is released upstream, it can come off the list. Once all of them have been, delete this folder and go back to the packages.
