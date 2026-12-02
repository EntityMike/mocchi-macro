# 02: A footer band of random keycaps

Status: resolved

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

**The art.** Copy the repo owner's 81 `keycap-*.png` exports into `art/png/` under their export names. They're in the same export folder as ticket 01's frames; get it from the repo owner, and don't write its path anywhere in the repo. Remove `footer-band.txt` and the `footer-band-*.png` tiles. In the main project's resources, the keycaps replace the tiles: exclude `keycap-*` from the mascot frames' glob and embed them on their own. The test project's copy of `art/*.txt`, there only for the `order` line, goes too.

**The band.** `FooterBand` builds the row once at startup, as now, but from keycaps picked at random:

- **The pool** is every embedded `keycap-*` resource, so adding a keycap later is just adding its PNG.
- **Each pick** is random, never the same keycap as the one before it.
- **Each keycap** is trimmed to its drawn part (26×23 in every current file) and drawn at 1×, pixel for pixel, with no 3× enlargement and nothing that grows with display scaling.
- **Keycaps sit 2 px apart**, laid from the left edge, 28 px from one left edge to the next. The last one is cut off at the row's right edge.
- **Each is raised a random 0–3 px**, so the band is 26 px tall, with a keycap raised 0 px sitting on the band's bottom edge.
- **The randomness is passed in.** The window passes a fresh `Random`, and the tests pass a seeded one.

**The window.** The footer row grows from 18 to 26 px at 100%, so the window is 8 px taller. Above 100% the row still scales with the window while the band stays 26 px, on the row's bottom edge. The update notice still takes the band's place, centered in the row.

**Docs and comments.** Wherever the footer band is still grass tiles, it becomes keycaps:

- `CLAUDE.md`'s art section: the embedded resources, the `FooterBand` bullet (no `order` line, random keycaps, drawn at 1×), and the bullet about art made by the archived script. In "Regenerating the art", keycaps are re-exported like the mascot's frames, and only the icon is left in the paragraph about the archived script.
- The header comments of `FooterBand` and `MainWindow`, and `MainWindow`'s comment on the footer row's height.
- `MascotArt`'s header and `LoadEnlarged`'s comment, which say the footer band's tiles are enlarged there too.

## Acceptance criteria

- [x] The 81 keycaps are in `art/png/`, and `footer-band.txt` and the old tiles are gone.
- [x] With a seeded `Random`, tests show:
  - [x] The band is exactly the row's width and 26 px tall.
  - [x] No two neighbors are the same keycap.
  - [x] Each keycap is raised 0–3 px.
  - [x] Left edges are 28 px apart.
  - [x] Keycaps are drawn pixel for pixel at 1×.
  - [x] Across many seeds, every keycap in the pool turns up.
- [x] The old test comparing the `order` line with the code is gone.
- [x] Each start shows a different row.
- [x] At real 100% scaling, the band is crisp, sits on the window's bottom edge, and nothing is cut off or overlapping except the last keycap at the right edge. (125% and 150% are deferred to ticket 03.)
- [x] With a newer release out, the update notice still replaces the band, centered in the taller row. Check this the way the release-1.0.0 spec did, with the tool's version temporarily set lower.
- [x] All other automated tests pass unchanged.

## User stories covered

1, 5

## Comments

- 2026-12-02: the export folder has 81 keycaps, not 76. The 76 left out exactly the blank keycap and ○ × □ △, which the spec's pool includes. All 81 are in, and the count is corrected here and in the spec.
- 2026-12-02: checked after implementing. The 81 keycaps in `art/png/` match the exports byte for byte, and `footer-band.txt` and the old tiles are gone. The four `FooterBandTests` cover the seeded criteria, and the `order` test is gone. All 111 tests pass, and no other test file changed.
- 2026-12-02: checked in the real window at 100%. A script started the tool twice and captured its window without touching the mouse or focus. The window's client area is 420×196, 8 px taller than before. Each capture's bottom 26 rows read back as 15 keycaps, each matching one PNG pixel for pixel at a raise of 0–3 px, with only window background around them, so nothing is smoothed, scaled, or overlapping. Keycaps raised 0 px reach the window's last row. At 420 px, 15 keycaps fill the row exactly, so only the last one's gap is cut off. The two starts showed different rows.
- 2026-12-02: checked the update notice with `AssemblyVersion` set to `0.9.0.0`, then set back. It showed "Version 1.0.0 is out: download" in the band's place. The text is centered across the row to within 2 px. Its visible text sits 9 px from the row's top and 6 px from its bottom, because `MiddleCenter` centers the font's whole line, the same as in the old 18 px row. The link wasn't clicked. The tool was ended rather than closed each time, so no settings folder was left behind.
- 2026-12-02: the by-hand checks at 125% and 150% scaling are deferred to ticket 03, which checks the icon and ticket 01's art at those scalings anyway. This ticket's scaling criterion is down to 100%.
