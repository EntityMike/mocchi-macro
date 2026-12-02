# 04: Review the live check against what it's for

Status: resolved

Blocked by: 01

Parent: [spec](../spec.md)

## Why

The live check's job is to show the real tool typing on a fake in-game keyboard and prove the clicks land on the right keys. Ticket 01 grew its mascot checks: each reaction is now compared with `MascotAnimation` frame by frame, and idle is timed by its blink. Watching it run, the repo owner found the animations hard to follow, which is fine, because they aren't what it's for. Ticket 01 also adds the animation viewer for looking the animations over, and `MascotAnimationTests` already checks their timings. So some of what the live check does may now belong elsewhere, or nowhere.

## What to do

Review `MocchiMacro.LiveCheck` with the repo owner and decide, check by check, what stays. Then refactor it to match.

**Stays, whatever else changes:** the runs over every key on the MR1 DX and MR2 DX fake keyboards, with their marked pictures, and the check that every click lands on its key.

**To decide:**

- **The mascot checks:**
  - Today they cover the idle blink's timing, the typing loop, success and error frame by frame, and the pixel-exact frame match ("crisp").
  - They're the only automated proof that `MainWindow` starts the right reaction at the right moment and draws its frames sharp. The viewer shows the art and timings by eye, but not that wiring.
  - Options: keep them as they are, cut them down to "the right reaction plays" (its first frame shows after Go), or drop them.
- **The other window checks:**
  - The startup message when the hotkey is taken.
  - The status line after each kind of Go.
  - Go cutting a reaction short.
  - Typing taking about as long as its clicks.
  - The window staying responsive.
- **Anything to add that fits the theme,** typing on the fake keyboard as a player would see it. Ideas to weigh:
  - The fake game window moved during typing, which the typist follows.
  - The fake game window minimized before Go, which the typist restores.
  - A window that isn't the reference size, so the click positions are scaled.
  - A non-16:9 window with black bars.

Whatever's decided, keep the header of `Program.cs` saying what the check proves and what it can't. Update `CLAUDE.md`'s live check section and the spec's live check bullet to match.

## Acceptance criteria

- [x] The repo owner chose what stays, goes, and is added, and the choices are recorded in this ticket's comments.
- [x] The live check does what was chosen, and still runs every key on both fake keyboards.
- [x] Its header, `CLAUDE.md`, and the spec describe it as it is.
- [x] The repo owner ran it and it passed.
- [x] All automated tests pass.

## User stories covered

None of the spec's directly. It's upkeep, prompted by ticket 01's changes to the live check.

## Comments

- 2026-12-02: the repo owner chose, check by check:
  - **The mascot checks stay as they are:** the idle blink's timing, the typing loop, success and error frame by frame, and the pixel-exact frame match. They're still the only proof of `MainWindow`'s wiring of the reactions.
  - **Stay:** the startup message when the hotkey is taken, the status line after each kind of Go, typing taking about as long as its clicks, and the window staying responsive.
  - **Goes:** Go cutting a reaction short, with the second MR2 DX run that checked it. Success's full play, from its rise into idle, moves to the first MR2 DX run, which now watches that long.
  - **Added,** each a Go on the fake keyboard checked by where its clicks land: the fake game window moved partway through typing, minimized before Go, at 1280×720 (scaled, no bars), and at 1440×900 (a 16:10 window with the picture between black bars, scaled too). `TypistTests` already covers the logic of each against a fake port; these prove it with real windows.
- 2026-12-02: the live check is refactored to match. The build is clean and all 111 automated tests pass. A review found no blocking bugs. Its fixes are in: a move not yet made is dropped when clicks are cleared, the MR1 DX run waits for the last success to end, and the header names two more limits (the move falls between clicks, and the minimized run starts with the tool in front). Left: the repo owner running the live check. "About two minutes" in `CLAUDE.md` and the header may want re-timing after that run.
- 2026-12-02, by hand: the repo owner ran the live check, and one check failed, "The tool came to the front", the minimized run's setup. The run itself passed: Go restored the fake game window and every click landed, likely because Windows gave the front to the tool when the fake window minimized. The live check had asked for the front from its main thread, which has no window; it now asks from the fake game window's own thread, which Windows allows while that window is in front. Its 1280×720 and 1440×900 pictures show every ring on its key. It needs another run.
- 2026-12-02: at the repo owner's ask, the first MR2 DX run types "Mocchi+Tiger" at 5 keys/s instead of 1, cutting its typing from about 23.6 s to 5.2 s. `TypistTests` already checks the 1 s spacing at 1 key/s against a fake clock, and a shorter text at 1 key/s would have saved little, since the 12 BS clicks alone take 12 s.
- 2026-12-02, by hand: the repo owner ran the live check with the front fix and the 5 keys/s run, and it passed. All criteria pass.
