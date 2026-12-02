# New art: the repo owner's own mascot, About picture, footer band, and icon

Status: ready-for-agent

## Problem Statement

The repo owner has drawn new pixel art for every place the tool shows art, in a pixel-art editor:

- the mascot's four animations
- the About box's picture
- 76 keycaps meant to replace the footer band's grass
- a 16 px icon

The tool can't use any of it as things stand. Its art comes from text pixel grids that `art/make-art.cs` turns into PNGs, so the editor's exports would have to be hand-converted into text, and then converted again after every later edit. The footer band is also a fixed, hand-picked order of grass tiles, while the repo owner wants a row of keycaps that comes out different on every start.

## Solution

The exported PNGs become the art's source, committed as they are (ADR 0009). The old grids, their palette, and `make-art.cs` are snapshotted into a plain folder next to the repo, `../make-art/`, and then removed from the repo.

- **The mascot** is still Mocchi, now shown as his arms at a keyboard, with an emoticon in a speech bubble saying how he feels. It still has four animations: idle, typing, success, and error. Success and error replace done and problem, matching the new files' names.
- **The About box** shows the new `about-1.png`: Saitama from One-Punch Man saying "OK".
- **The footer band** becomes a row of keycaps, picked at random once at startup, so each start has its own row.
- **The icon** becomes a single M keycap. It has a hand-drawn 16 px version, and the other sizes are derived from it and from the 32 px keycap. A small `art/icon/make-icon.cs` packs them into `Mocchi.ico`.
- **`art/README.md`** says the art is all the repo owner's own: using it elsewhere needs their permission and credit, and sharing the tool as released is fine.

## User Stories

1. As the repo owner, I want the tool to use the PNGs I export from my pixel-art editor as they are, so that changing the art is a re-export, not a conversion.
2. As the repo owner, I want the old art and its build script kept in a folder outside the repo, so that nothing I made before is lost.
3. As the repo owner, I want the repo to say the art is mine and can't be reused without my permission and credit, so that it isn't taken for the code's license.
4. As an organizer, I want the mascot to react while Go types and after, as before, so that I still see at a glance how typing went.
5. As an organizer, I want the footer band to look a little different every time I start the tool, so that the window feels alive without anything moving.
6. As an organizer, I want an icon that reads as "Mocchi Macro" in the taskbar and title bar, so that I can find the tool among my windows.
7. As an organizer, I want the About box to show the new picture, so that the tool's art is consistent.

## Implementation Decisions

- **The art folder** afterwards:
  - `art/png/`: the mascot's frames (`idle-1`…`idle-4`, `typing-1`…`typing-4`, `success-1`…`success-3`, and `error-1`…`error-3`), `about-1`, and the 76 `keycap-*` files. All are 32×32 PNGs, under the editor's export names.
  - `art/icon/`: `icon-16.png`, `icon-32.png`, `make-icon.cs`, and `Mocchi.ico`.
  - `art/README.md`: the art's terms.
  - The editor's project file isn't committed.
- **The snapshot.** Before anything in `art/` changes, everything in it is copied to `../make-art/`, a plain folder next to the repo and not a git repo: `cp -rf art/* ../make-art/`. Then `make-art.cs`, `palette.txt`, every grid `.txt` file, and the old PNGs leave the repo, each in the ticket that replaces what it fed.
- **The mascot**, still enlarged a fixed 3× at every display scaling. Its timings live only in `MascotAnimation` now. With the grids gone, there's no `play` line to copy them from or check them against.
  - **Idle** loops `1 3000, 2 80, 3 80, 4 1000, 3 80, 2 80`: the hands wait, then the emoticon pops up between them, stays for a second, and sinks back.
  - **Typing** loops `1 170, 2 170, 3 170, 4 170`, a straight loop at about 6 frames a second, as the editor previews it.
  - **Success** and **error** each play `1 150, 2 150, 3 200` once, then hold their last frame for 2 s before idle resumes, as done and problem do today.
  - All of these are first guesses, to tune by eye once it's running.
  - **Names:** done becomes success and problem becomes error, everywhere the code says them (`PlayDone` becomes `PlaySuccess`, `PlayProblem` becomes `PlayError`, and so on), so the code matches the files.
- **The About box** keeps loading `about-1`, now the new picture. Names in its code that say "trophy" are renamed.
- **The footer band:**
  - **The pool:** every embedded `keycap-*` PNG, all 76, the blank one and the ○ × □ △ symbols included. Adding a keycap later is just adding its PNG.
  - **Picking:** at random, once at startup, laid left to right until the row is full. Repeats are allowed, but never the same keycap twice in a row.
  - **Size:** each keycap is drawn whole at 1×, its pixels unenlarged, at every display scaling. That makes its pixels a third the size of the mascot's. At higher scaling the row is wider, so more keycaps fit.
  - **Placement:** each keycap is trimmed to its drawn part (26×23 in every current file), and they sit 2 px apart. Each is raised a random 0–3 px, so the band is 26 px tall, with the lowest keycaps on the window's bottom edge. The last keycap is cut off at the right edge.
  - **The footer row** grows from 18 to 26 px at 100% and scales with the window as before, with the band on its bottom edge.
  - **The update notice** still takes the band's place, centered in the row.
  - The randomness comes in from outside (a `Random` passed in), so the tests can seed it.
  - Rejected: **keycaps at 3× to match the mascot**, whole or sunk into the window's bottom edge, and **at 2×**. In previews at 420 px, the repo owner found too few keycaps fit, and 2× with wide gaps looked too spread out. 1× with 2 px gaps looked best.
  - Rejected: **keycaps that grow with display scaling.** It keeps their size steady beside the text, but it's a scaling rule the mascot doesn't have.
- **The icon:**
  - `icon-16.png` is the repo owner's 16 px M keycap, cropped from the 32×32 canvas it was drawn on to 16×16.
  - `icon-32.png` is `keycap-upper-m.png` as it is. It's already as centered as 23 rows in 32 can be.
  - `Mocchi.ico` holds 16, 32, 48, and 256 px images. 48 is the 16 enlarged 3×, a whole multiple that fills the space where the 32 would sit in wide margins. 256 is the 32 enlarged 8×. As now, 256 is stored as PNG and the rest as bitmaps.
  - `make-icon.cs` reads the two PNGs and writes `Mocchi.ico`, byte-for-byte the same on every run. It's compiled with the C# 5 `csc.exe` that ships with .NET Framework, as `make-art.cs` was, with the commands in its header. Its ICO-writing code can be taken from the archived `make-art.cs`.
  - The project's `ApplicationIcon` and the embedded icon resource point at `art/icon/Mocchi.ico`.
- **`art/README.md`** is short: every piece of art in the repo was made by the repo owner, using any of it elsewhere needs their permission and, if given, credit, and sharing the tool itself as released is fine. `LICENSE` isn't changed, by the repo owner's choice (ADR 0007). The root README's line saying the mascot art is under the MIT license is reworded to point to `art/README.md`.
- **Docs.** `GLOSSARY.md` already has **Keycap** and the new **Footer band**, and ADRs 0007 and 0009 are written. Each ticket updates `CLAUDE.md` and the README where they describe what it changes: the art section, "Regenerating the art", the mascot's reactions, and `FooterBand`.

## Testing Decisions

- **The mascot's animations,** in automated tests: idle loops, typing loops, success and error play once, hold 2 s, then return to idle, and a new Play cuts the current one short. They're checked against the timings above, now written out in the tests, since there's no `play` line to read them from.
- **Every frame the code names exists:** a test loads each frame `MascotAnimation` can return, plus `about-1`, from the embedded resources, so a misspelled or missing PNG fails a test instead of crashing the window.
- **Sharp enlargement:** `MascotArtTests` checks a pixel and its neighbors in `idle-1` at 3×. It's re-pointed at a detail in the new art.
- **The footer band,** with a seeded `Random`:
  - the band is exactly the row's width and 26 px tall
  - neighbors are never the same keycap
  - each keycap is raised 0–3 px, and they're spaced 28 px apart, left edge to left edge
  - across many seeds, every keycap in the pool turns up
  - the keycaps are drawn at 1×, pixel for pixel.
- **The icon:** the `.exe` and the window carry the new icon. `Mocchi.ico` holds 16, 32, 48, and 256 px images, and running `make-icon.cs` twice gives the same bytes.
- **The live check** is updated to the new frame names and timings (the idle check watches for the emoticon popping up about every 4.3 s, and the typing loop is 680 ms), and the repo owner runs it. Its pixel-exact frame match covers the new art too: all 15 mascot frames differ from each other.
- **By hand,** by the repo owner, at real 100%, 125%, and 150% scaling:
  - the mascot is crisp in every animation
  - the About box shows the new picture
  - the footer band is crisp and different on each start, with nothing cut off but the last keycap
  - the update notice still replaces the band
  - the icon looks right in the title bar, the taskbar, and Explorer.
- The typist, the keyboard layouts, and the update check are untouched, so their tests pass unchanged.

## Out of Scope

- The release that ships the new art, and its changelog entry, which `docs/releasing.md` covers.
- Changing `LICENSE`.
- Committing the pixel-art editor's project file.
- Animating the footer band.

## Further Notes

- Decided in a grilling session on 2026-12-01, with footer previews drawn from the repo owner's keycaps.
