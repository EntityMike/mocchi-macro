# 01: Snapshot the old art, then switch to the new mascot and About art

Status: ready-for-agent

Parent: [spec](../spec.md)

## What to build

**First, the snapshot.** Before anything in `art/` changes, copy all of it to `../make-art/`, a plain folder next to the repo (`cp -rf art/* ../make-art/`). If that folder already has files in it, stop and ask the repo owner.

**Then the new art.** Copy the repo owner's exported mascot frames and About picture into `art/png/` under their export names: `idle-1`…`idle-4`, `typing-1`…`typing-4`, `success-1`…`success-3`, `error-1`…`error-3`, and `about-1`. Get the source folder from the repo owner.

Remove from the repo:

- the old mascot PNGs (`done-*`, `problem-*`, and the old `idle-*`, `typing-*`, and `about-1`)
- `make-art.cs`, `palette.txt`, `icon-16.txt`, `icon-32.txt`, and the mascot grids (`idle.txt`, `typing.txt`, `done.txt`, `problem.txt`, and `about.txt`).

Keep `footer-band.txt`, the `footer-band-*.png` tiles, and `art/Mocchi.ico` until tickets 02 and 03 replace them. The tiles and the icon are committed files, so they don't need `make-art.cs` to exist.

**The code:**

- `MascotAnimation` gets the spec's timings: idle `1 3000, 2 80, 3 80, 4 1000, 3 80, 2 80` looping, typing `1 170, 2 170, 3 170, 4 170` looping, and success and error each `1 150, 2 150, 3 200` once, then the 2 s hold. Its comments no longer say the timings are copied from `play` lines.
- Done becomes success and problem becomes error throughout: `PlayDone` becomes `PlaySuccess`, `PlayProblem` becomes `PlayError`, and the same goes for comments and the live check.
- The About box's "trophy" names and comments describe the new picture.
- The main project's resource glob for mascot frames still excludes the footer band's tiles. It needs no other change.

**The tests:**

- `MascotAnimationTests` drops its check against `play` lines, and checks the behavior against the new timings written out in the test.
- A new test loads every frame `MascotAnimation` can return, plus `about-1`, from the embedded resources.
- `MascotArtTests` re-points its sharp-enlargement check at a detail in the new `idle-1`.

**The live check:** update its frame names and timings. The idle check watches for `idle-4` about every 4.3 s, the typing loop is `typing-1`…`typing-4` over 680 ms with a longest frame of 170 ms, and success and error each play 1–2–3, then idle. Don't run it. The repo owner does.

**`art/README.md`:** a short file saying every piece of art in the repo was made by the repo owner, naming them as `LICENSE`'s copyright line does. Using any of it elsewhere needs their permission and, if given, credit, and sharing the tool itself as released is fine. Ask the repo owner how they want to be asked for permission. In the root README, reword the line saying the mascot art is under the MIT license to point to `art/README.md`, and update the mascot's description: Mocchi's arms at a keyboard, giving a thumbs-up when typing is done and a thumbs-down when it isn't.

**`CLAUDE.md`:** rewrite the art section and "Regenerating the art" for PNGs as the source (ADR 0009). The footer band's and the icon's parts can say they're still made the old way until tickets 02 and 03.

## Acceptance criteria

- [ ] `../make-art/` holds a copy of everything `art/` held before this ticket.
- [ ] The new frames and `about-1` are in `art/png/` under their export names, and the old mascot PNGs, grids, palette, icon grids, and `make-art.cs` are gone from the repo.
- [ ] The mascot plays the new idle, typing, success, and error animations with the spec's timings, and the About box shows the new picture.
- [ ] No code, test, or comment says done, problem, or trophy for the mascot.
- [ ] All automated tests pass, including the new one that loads every named frame.
- [ ] The live check is updated to the new frames and timings, and the repo owner ran it and it passed.
- [ ] By hand, at real 100%, 125%, and 150% scaling, the mascot is crisp in every animation and the About box's picture is crisp.
- [ ] `art/README.md` exists with the repo owner's terms, the root README points to it, and `LICENSE` is unchanged.

## User stories covered

1, 2, 3, 4, 7
