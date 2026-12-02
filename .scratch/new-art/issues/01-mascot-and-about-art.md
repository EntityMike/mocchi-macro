# 01: Snapshot the old art, then switch to the new mascot and About art

Status: resolved

Parent: [spec](../spec.md)

## What to build

**First, the snapshot.** Before anything in `art/` changes, copy all of it to `../make-art/`, a plain folder next to the repo (`cp -rf art/* ../make-art/`). If that folder already has files in it, stop and ask the repo owner.

**Then the new art.** Copy the repo owner's exported mascot frames and About picture into `art/png/` under their export names: `idle-1`…`idle-4`, `typing-1`…`typing-4`, `success-1`…`success-3`, `error-1`…`error-3`, and `about-1`. Get the source folder from the repo owner. (The reopening below adds `idle-5`, `success-4`, `error-4`, and the About box's animation.)

Remove from the repo:

- the old mascot PNGs (`done-*`, `problem-*`, and the old `idle-*`, `typing-*`, and `about-1`)
- `make-art.cs`, `palette.txt`, `icon-16.txt`, `icon-32.txt`, and the mascot grids (`idle.txt`, `typing.txt`, `done.txt`, `problem.txt`, and `about.txt`).

Keep `footer-band.txt`, the `footer-band-*.png` tiles, and `art/Mocchi.ico` until tickets 02 and 03 replace them. The tiles and the icon are committed files, so they don't need `make-art.cs` to exist.

**The code:**

- `MascotAnimation` gets the spec's timings, as "Livelier reactions" below has them. The first guesses this ticket started with, and how they were tuned, are in the comments. Its comments no longer say the timings are copied from `play` lines.
- Done becomes success and problem becomes error throughout: `PlayDone` becomes `PlaySuccess`, `PlayProblem` becomes `PlayError`, and the same goes for comments and the live check.
- The About box's "trophy" names and comments describe the new picture.
- The main project's resource glob for mascot frames still excludes the footer band's tiles. It needs no other change.

**The tests:**

- `MascotAnimationTests` drops its check against `play` lines, and checks the behavior against the new timings written out in the test.
- A new test loads every frame `MascotAnimation` can return, the About box's included, from the embedded resources.
- `MascotArtTests` re-points its sharp-enlargement check at a detail in the new `idle-1`.

**The live check:** update its frame names and timings, reading the timings from `MascotAnimation` rather than keeping copies. The typing loop is `typing-1`…`typing-4` over 680 ms with a longest frame of 170 ms. "Livelier reactions" below says how idle and the reactions are checked. Don't run it. The repo owner does. Ticket 04 then reviews what the live check should cover.

**`art/README.md`:** a short file saying every piece of art in the repo was made by the repo owner, calling them that rather than by name, as the repo owner chose. Using any of it elsewhere needs their permission and, if given, credit, and sharing the tool itself as released is fine. Ask the repo owner how they want to be asked for permission. In the root README, reword the line saying the mascot art is under the MIT license to point to `art/README.md`, and update the mascot's description: Mocchi's arms at a keyboard, giving a thumbs-up when typing is done and a thumbs-down when it isn't.

**`CLAUDE.md`:** rewrite the art section and "Regenerating the art" for PNGs as the source (ADR 0009). The footer band's and the icon's parts can say they're still made the old way until tickets 02 and 03.

**Livelier reactions (added on reopening).** After the first by-hand checks, the repo owner chose to make the reactions livelier, from previews of mock frames. They draw three more frames, exported under these names:

- `success-4`: success-3 with the sparkles twinkled and the thumb a pixel higher
- `error-4`: error-3 with the anger mark a pixel bigger and the thumb a pixel lower
- `idle-5`: idle-4 with the face's eyes closed

The animations become:

- **Idle** loops `1 4000, 2 120, 3 120, 4 700, 5 120, 4 680, 3 120, 2 120`, so the face blinks once while it's up. A loop is still 5980 ms.
- **Success:** the bubble rises (`idle-2 120, idle-3 120`), then `success-1 300, success-2 300`, then `success-3 300, success-4 300` four times, so the sparkles twinkle and the thumb pumps. Then the bubble sinks (`idle-4 300, idle-3 120, idle-2 120`), and idle starts from its beginning.
- **Error:** the same, with `error-3 400, error-4 200` four times in the middle, so the anger mark throbs and the thumb jabs.
- The bubble rises every time, even when it's already up. That only happens on a Go with an empty box during a reaction or while idle's face is up. It dips the bubble for a quarter-second, and avoiding it isn't worth the code.

The live check compares each reaction with what `MascotAnimation` plays, frame by frame, rather than with a list of its own, and times idle by the blink.

**The About box's animation (added on reopening).** The repo owner also turned the About picture into six frames, `about-1`…`about-6`: the old `about-1` is now `about-6`, with Saitama staring, the speech bubble's tail drawn out, and the bubble popping up empty before "OK". Chosen from previews of four timings, the box plays them once each time it opens, timed from when it shows: `1 1500, 2 120, 3 120, 4 120, 5 500`, then `about-6` stays. The timing lives in `MascotAnimation` as `AboutFrameAt`, so every animation's timings are in one place.

**The animation viewer (added on reopening).** The live check plays the animations, but they're hard to watch while it types. So a fourth project in the solution, `MocchiMacro.AnimationViewer`, opens one window that plays every animation side by side at its real speed, over and over, for looking a change over before going on:

- idle and typing, looping as in the tool
- success and error, each from its rise to its sink, then a second of idle before it plays again
- the About box's art, played once, then "OK" held for two seconds before it starts over.

It takes its frames from `MascotArt` and its timings from `MascotAnimation`, so it shows exactly what the tool would, at the same 3×, and it's per-monitor DPI aware like the tool, so the pixels are the screen's own. Each picture has its frame's name under it. `MascotAnimation` gains `AboutToOkMs` for the About loop, checked by the test that checks the other timings programs read. `CLAUDE.md` gets the command to run it.

## Acceptance criteria

- [x] `../make-art/` holds a copy of everything `art/` held before this ticket.
- [x] The new frames and `about-1` are in `art/png/` under their export names, and the old mascot PNGs, grids, palette, icon grids, and `make-art.cs` are gone from the repo.
- [x] The mascot plays the new idle, typing, success, and error animations with the spec's timings, and the About box shows the new picture.
- [x] No code, test, or comment says done, problem, or trophy for the mascot.
- [x] All automated tests pass, including the new one that loads every named frame.
- [x] The live check is updated to the new frames and timings, and the repo owner ran it and it passed.
- [x] By hand, at real 100% scaling, the mascot is crisp in every animation and the About box's picture is crisp. (125% and 150% are deferred to ticket 03.)
- [x] `art/README.md` exists with the repo owner's terms, the root README points to it, and `LICENSE` is unchanged.
- [x] `success-4`, `error-4`, `idle-5`, and `about-1`…`about-6` are in `art/png/` under those names.
- [x] Success and error rise, hold their two-frame loop, and sink as above, and idle blinks once a loop.
- [x] The About box plays `about-1`…`about-6` once when it opens, at the timing above, then stays on "OK".
- [x] The animation viewer builds with the solution and plays every animation as above, and the repo owner looked them over in it.

## User stories covered

1, 2, 3, 4, 7, 8

## Comments

- 2026-12-01, by hand: the repo owner ran the live check with the spec's first-guess timings (idle `1 3000, 2 80, 3 80, 4 1000, 3 80, 2 80`, and success and error `1 150, 2 150, 3 200` then a 2 s hold), and it passed. Success and error looked rushed, and idle needed a longer wait on idle-1 and slower 2–3–4. The timings are now idle `1 4000, 2 120, 3 120, 4 1500, 3 120, 2 120` (about 6 s a loop) and success and error `1 300, 2 300, 3 400`, still with the 2 s hold. The tests and the live check follow, so the live check needs another run.
- 2026-12-01: the by-hand checks at 125% and 150% scaling are deferred to ticket 03, which checks the icon at those scalings anyway. This ticket's scaling criterion is down to 100%.
- 2026-12-01, by hand: the live check passed again with the tuned timings, and the repo owner found the timings good for now. The About box shows the new picture, crisp at 100%. All criteria pass. An idea for later, not part of this ticket: success's sparkles and error's swirl freeze during the 2 s hold, which might look lifeless; a hold-frame variant or a looped hold could fix that once the timings have been seen in real use.
- 2026-12-02: reopened for livelier reactions (see "Livelier reactions" under What to build). The live check and the by-hand check at 100% are unticked until they're redone with the new frames. Rising only when the bubble isn't already up was considered and dropped: the stutter it avoids needs an empty-box Go at just the wrong moment, and it's harmless.
- 2026-12-02: the three new frames and the six About frames are in. All 23 frames are 32×32, opaque or fully transparent, and differ from each other, and the older frames are unchanged. error-4's anger mark now touches the keyboard's bottom outline with no gap row; left to the repo owner's eye.
- 2026-12-02: checked after the reopening. The repo owner ran the live check with the new frames and reactions, and it passed, including its pixel-exact frame match at 100%, so the mascot is crisp in every frame it showed. The nine new PNGs are in `art/png/` and embedded in the `.exe`. A script opened the real About box at 100% and matched what it showed against the frames, pixel for pixel, every 15 ms for 6 s: about-1 through about-6 came on within 40 ms of their times, every capture matched exactly once the window had faded in, and "OK" stayed. Left: the repo owner looking the animations over in the viewer, and judging error-4's anger mark.
- 2026-12-02, by hand: the repo owner looked every animation over in the viewer and found them fine, and is OK with error-4's anger mark briefly touching the keyboard's outline. All criteria pass, so the ticket is closed.
- 2026-12-02, after closing: the About box's copyright line said "· MIT license" under art that isn't MIT, which the README fix above missed. It now says "· Code: MIT license".
