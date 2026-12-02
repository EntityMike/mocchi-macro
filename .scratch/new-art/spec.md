# New art: the repo owner's own mascot, About picture, footer band, and icon

Status: resolved

## Problem Statement

The repo owner has drawn new pixel art for every place the tool shows art, in a pixel-art editor:

- the mascot's four animations
- the About box's picture
- 81 keycaps meant to replace the footer band's grass
- a 16 px icon

The tool can't use any of it as things stand. Its art comes from text pixel grids that `art/make-art.cs` turns into PNGs, so the editor's exports would have to be hand-converted into text, and then converted again after every later edit. The footer band is also a fixed, hand-picked order of grass tiles, while the repo owner wants a row of keycaps that comes out different on every start.

## Solution

The exported PNGs become the art's source, committed as they are (ADR 0009). The old grids, their palette, and `make-art.cs` are snapshotted into a plain folder next to the repo, `../make-art/`, and then removed from the repo.

- **The mascot** is still Mocchi, now shown as his arms at a keyboard, with an emoticon in a speech bubble saying how he feels. It still has four animations: idle, typing, success, and error. Success and error replace done and problem, matching the new files' names.
- **The About box** shows Saitama from One-Punch Man in six frames (`about-1`…`about-6`): each time the box opens he stares, then says "OK" in a speech bubble, which stays.
- **The footer band** becomes a row of keycaps, picked at random once at startup, so each start has its own row.
- **The icon** becomes a single M keycap. It has a hand-drawn 16 px version, and the other sizes are derived from it and from the 32 px keycap. A small `art/icon/make-icon.cs` packs them into `MocchiMacro.ico`.
- **`art/README.md`** says the art is all the repo owner's own: using it elsewhere needs their permission and credit, and sharing the tool as released is fine.

## User Stories

1. As the repo owner, I want the tool to use the PNGs I export from my pixel-art editor as they are, so that changing the art is a re-export, not a conversion.
2. As the repo owner, I want the old art and its build script kept in a folder outside the repo, so that nothing I made before is lost.
3. As the repo owner, I want the repo to say the art is mine and can't be reused without my permission and credit, so that it isn't taken for the code's license.
4. As an organizer, I want the mascot to react while Go types and after, as before, so that I still see at a glance how typing went.
5. As an organizer, I want the footer band to look a little different every time I start the tool, so that the window feels alive without anything moving.
6. As an organizer, I want an icon that reads as "Mocchi Macro" in the taskbar and title bar, so that I can find the tool among my windows.
7. As an organizer, I want the About box to show the new picture, so that the tool's art is consistent.
8. As the repo owner, I want to watch every animation play at its real speed in one window, so that I can look a change to the art or its timings over before going on.

## Implementation Decisions

- **The art folder** afterwards:
  - `art/png/`: the mascot's frames (`idle-1`…`idle-5`, `typing-1`…`typing-4`, `success-1`…`success-4`, and `error-1`…`error-4`), `about-1`…`about-6`, and the 81 `keycap-*` files. All are 32×32 PNGs, under the editor's export names.
  - `art/icon/`: `icon-16.png`, `icon-32.png`, `make-icon.cs`, and `MocchiMacro.ico`.
  - `art/README.md`: the art's terms.
  - The editor's project file isn't committed.
- **The snapshot.** Before anything in `art/` changes, everything in it is copied to `../make-art/`, a plain folder next to the repo and not a git repo: `cp -rf art/* ../make-art/`. Then the old art leaves the repo. Ticket 01 removes `make-art.cs`, `palette.txt`, the mascot's and the icon's grids, and the old mascot PNGs. The footer band's tiles and `footer-band.txt` are committed files that don't need the script, so they stay until ticket 02 replaces them, and `art/Mocchi.ico` stays until ticket 03 does.
- **The mascot**, still enlarged a fixed 3× at every display scaling. Its timings live only in `MascotAnimation` now. With the grids gone, there's no `play` line to copy them from or check them against.
  - **Idle** loops `1 4000, 2 120, 3 120, 4 700, 5 120, 4 680, 3 120, 2 120`: the hands wait, then the emoticon pops up between them, blinks once, and sinks back.
  - **Typing** loops `1 170, 2 170, 3 170, 4 170`, a straight loop at about 6 frames a second, as the editor previews it.
  - **Success** and **error** each start with the bubble rising (`idle-2 120, idle-3 120`), play `1 300, 2 300`, then alternate their last two frames for 2.4 s so the hold keeps moving: success `3 300, 4 300` (sparkles twinkle, thumb pumps), error `3 400, 4 200` (anger mark throbs, thumb jabs). Then the bubble sinks (`idle-4 300, idle-3 120, idle-2 120`) and idle resumes from its beginning. The bubble rises every time, even when it's already up.
  - These were tuned by eye after the first by-hand checks, from first guesses of shorter frames and a still hold; ticket 01's comments have the history.
  - **Names:** done becomes success and problem becomes error, everywhere the code says them (`PlayDone` becomes `PlaySuccess`, `PlayProblem` becomes `PlayError`, and so on), so the code matches the files.
- **The About box** plays `about-1`…`about-6` once each time it opens, timed from when it shows: `1 1500, 2 120, 3 120, 4 120, 5 500`, then `about-6` ("OK") stays. The deadpan stare and the beat with the empty bubble are the joke, and playing once keeps it from distracting from the text. The timing lives in `MascotAnimation` with the mascot's. Names in its code that say "trophy" are renamed.
- **The animation viewer,** `MocchiMacro.AnimationViewer`, is a fourth project in the solution. It opens one window that plays every animation side by side at its real speed, over and over: idle and typing loop, success and error play rise to sink with a second of idle between, and the About box's art plays once and holds "OK" for two seconds. It takes its frames from `MascotArt` and its timings from `MascotAnimation`, so it can't drift from the tool. It's per-monitor DPI aware like the tool, and it doesn't ship.
- **The footer band:**
  - **The pool:** every embedded `keycap-*` PNG, all 81, the blank one and the ○ × □ △ symbols included. Adding a keycap later is just adding its PNG.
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
  - `MocchiMacro.ico` holds 16, 32, 48, and 256 px images. 48 is the 16 enlarged 3×, a whole multiple that fills the space where the 32 would sit in wide margins. 256 is the 32 enlarged 8×. As now, 256 is stored as PNG and the rest as bitmaps.
  - `make-icon.cs` reads the two PNGs and writes `MocchiMacro.ico`, byte-for-byte the same on every run. It's compiled with the C# 5 `csc.exe` that ships with .NET Framework, as `make-art.cs` was, with the commands in its header. Its ICO-writing code can be taken from the archived `make-art.cs`.
  - The project's `ApplicationIcon` and the embedded icon resource point at `art/icon/MocchiMacro.ico`.
- **`art/README.md`** is short: every piece of art in the repo was made by the repo owner, using any of it elsewhere needs their permission and, if given, credit, and sharing the tool itself as released is fine. `LICENSE` isn't changed, by the repo owner's choice (ADR 0007). The root README's line saying the mascot art is under the MIT license is reworded to point to `art/README.md`. The About box's copyright line says "Code: MIT license" rather than just "MIT license", so it doesn't suggest the art is MIT too.
- **Docs.** `GLOSSARY.md` already has **Keycap** and the new **Footer band**, and ADRs 0007 and 0009 are written. Each ticket updates `CLAUDE.md` and the README where they describe what it changes: the art section, "Regenerating the art", the mascot's reactions, and `FooterBand`.

## Testing Decisions

- **The mascot's animations,** in automated tests: idle loops, typing loops, success and error rise, play, hold their two-frame loop, sink, then return to idle, and a new Play cuts the current one short. They're checked against the timings above, now written out in the tests, since there's no `play` line to read them from.
- **Every frame the code names exists:** a test loads each frame `MascotAnimation` can return, and every frame of the About box's animation, from the embedded resources, so a misspelled or missing PNG fails a test instead of crashing the window.
- **Sharp enlargement:** `MascotArtTests` checks a pixel and its neighbors in `idle-1` at 3×. It's re-pointed at a detail in the new art.
- **The footer band,** with a seeded `Random`:
  - the band is exactly the row's width and 26 px tall
  - neighbors are never the same keycap
  - each keycap is raised 0–3 px, and they're spaced 28 px apart, left edge to left edge
  - across many seeds, every keycap in the pool turns up
  - the keycaps are drawn at 1×, pixel for pixel.
- **The icon:** the `.exe` and the window carry the new icon, and `MascotArtTests`' icon test is re-pointed from the old face at a detail in the 16 px M keycap. `MocchiMacro.ico` holds 16, 32, 48, and 256 px images, and running `make-icon.cs` twice gives the same bytes.
- **The live check** is updated to the new frame names and timings (the idle check times the blink, about every 6 s, the typing loop is 680 ms, and each reaction is compared frame by frame with what `MascotAnimation` plays), and the repo owner runs it. Its pixel-exact frame match covers the new art too: all 23 frames, the mascot's 17 and the About box's 6, differ from each other. Ticket 04 then reviewed what the live check should cover, now that the animation viewer shows the animations and the tests check their timings: the mascot checks stay as they are, Go cutting a reaction short is no longer checked, and it now also types into the fake game window moved partway through, minimized before Go, at 1280×720, and at 1440×900 between black bars.
- **The animation viewer** has no automated tests of its own: it only shows what `MascotArt` and `MascotAnimation` give it, and those are tested. The test that checks the timings other programs read covers `AboutToOkMs`, which it uses.
- **By hand,** by the repo owner, at real 100%, 125%, and 150% scaling:
  - the mascot is crisp in every animation, which the animation viewer shows all at once
  - the About box plays its animation once and stays on "OK"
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
- On 2026-12-02, after the first by-hand checks, ticket 01 was reopened for livelier reactions and the About box's animation, both chosen from previews, and then for the animation viewer. Ticket 04 was added to review the live check against its purpose.
