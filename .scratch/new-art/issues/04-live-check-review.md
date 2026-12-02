# 04: Review the live check against what it's for

Status: needs-triage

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

- [ ] The repo owner chose what stays, goes, and is added, and the choices are recorded in this ticket's comments.
- [ ] The live check does what was chosen, and still runs every key on both fake keyboards.
- [ ] Its header, `CLAUDE.md`, and the spec describe it as it is.
- [ ] The repo owner ran it and it passed.
- [ ] All automated tests pass.

## User stories covered

None of the spec's directly. It's upkeep, prompted by ticket 01's changes to the live check.
