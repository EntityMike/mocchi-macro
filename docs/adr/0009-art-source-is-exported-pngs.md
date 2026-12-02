# The art's source is the PNGs exported from a pixel-art editor

The repo owner draws the art in a pixel-art editor and exports one PNG per frame, keycap, and icon size. Those PNGs are committed as they are, under the names they're exported with, and they're the source of truth: `art/png/` for the mascot, the About box, and the keycaps, and `art/icon/` for the icon. A re-export overwrites them directly. The editor's own project file isn't committed.

This replaced text pixel grids (`art/*.txt`) that a build script turned into the PNGs and the icon. That script and its grids were archived outside the repo.

## Considered Options

- **Keep the text grids,** converting each export into a grid. Rejected: the art is drawn in the editor, so every change would be a round trip through text nobody edits by hand, and the new art's colors would all need palette letters.
- **Commit the editor's project file too.** Rejected by the repo owner; the PNGs are what the tool uses.

## Consequences

- The `.exe`'s icon still has to be a real `.ico` file, which the editor doesn't write. `art/icon/make-icon.cs` packs the icon PNGs into one.
- The mascot's frame timings now live only in the code. There's no grid file's `play` line to check them against.
- Nothing checks the art's colors or sizes on the way in, as the grid script did. A wrong size shows up in the window or the tests.
