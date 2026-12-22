# 02: Prove the Ent. click lands, in the live check and the real games

Status: resolved

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

Nothing has clicked Ent. in either real game yet, and its positions come from screenshots, so this ticket proves the click lands.

**The live check:**

- The tool window driver can tick and untick the Run search checkbox and read its label.
- New Go runs with Run search on, in each game:
  - a short search text, whose clicks end on the blue Ent. ring
  - a 12-character search text: MR1 DX clicks END last, and MR2 DX clicks no Ent.
- Each run checks the status line: "moved on" after each of those runs, and "press END" after an MR1 DX 12-character run with Run search off.
- It checks the checkbox's label reads "Press END after" with MR1 DX selected and "Press Ent. after" with MR2 DX.
- The existing runs keep Run search off, so they're unchanged.
- The header and the comments about the blue ring no longer say no Go clicks Ent.

Don't run it. The repo owner does.

**By hand in the real games**, by the repo owner, with the steps written here for them. In each game, with Run search on, type a short name and a 12-character name, in a window at two sizes and in fullscreen. Each time the search runs, and in MR2 DX the 12-character name clicks nothing on the next screen. With Run search off, MR1 DX with 12 characters leaves the cursor on END and the status line says to press END. If the game drops the Ent. click, record it here: a pause before Ent. gets decided then.

## Acceptance criteria

- [ ] The live check covers the Run search runs, the status lines, and the checkbox label above, and the repo owner ran it and it passed.
- [x] The live check's header and comments describe Run search.
- [x] By hand in MR1 DX, END is clicked and the search runs for a short and a 12-character name, at two window sizes and in fullscreen.
- [x] By hand in MR2 DX, Ent. is clicked and the search runs for a short name, and the 12-character name moves on with nothing clicked on the next screen, at two window sizes and in fullscreen.
- [x] By hand with Run search off, MR1 DX with 12 characters leaves the cursor on END, and the status line says to press END.

## User stories covered

1, 5, 6, 8, 9

## Comments

**2026-12-19, implementation.**

- The live check now ends with Run search runs in each game, in a fake game window of their own, at 5 keys/s: "Mocchi" (6 characters), which must end with a click on the blue Ent. ring, then "Mocchi+Tiger" (12), which must end on END in MR1 DX and click no Ent. in MR2 DX. Each must say the game moved on. Their pictures are `mr1-run-search-short.png`, `mr1-run-search-12.png`, `mr2-run-search-short.png`, and `mr2-run-search-12.png`.
- The existing MR1 DX run (12 characters, Run search off) now checks the status line says to press END, and the existing MR2 DX run checks it says moved on. Run search is set off right after the tool starts, so every other run is as before.
- A new section near the start checks the checkbox's label in each game.
- The tool window driver finds the checkbox by its accessibility role, and reads whether it's ticked the same way, since WinForms draws its own buttons and Windows doesn't keep their check. It ticks it with a click message, only when it's the other way.
- Found on the way: the driver's game switch changed the dropdown's selection but never told the window, because WinForms' control ID overflowed the 16 bits the message holds it in. Earlier runs didn't notice, since the window reads the selection when Go is pressed, and each run sets its own search text. Fixed, as the label check needs it. Switching games now also clears the search text box, as a real pick does; every run sets its text after switching.
- Checked against the real tool without the live check (no mouse, no Go): the labels read "Press END after" and "Press Ent. after" after each switch, and the checkbox ticks and unticks. The live check itself wasn't run. All 125 automated tests pass.

**Steps for the hand check in the real games.** Use two search texts each time: a short one, such as `Mocchi`, and a 12-character one, such as `Mocchi+Tiger` (any monster names will do). Run each step in a window at two sizes and in fullscreen.

1. MR1 DX, Run search on (**Press END after** checked): Go with the short search text, then the 12-character one. Each time the search runs, and the status line says the game moved on.
2. MR2 DX, Run search on (**Press Ent. after** checked): Go with the short search text; the search runs. Go with the 12-character search text; the game moves on by itself, and nothing is clicked on the next screen. Both times the status line says the game moved on.
3. MR1 DX, Run search off: Go with the 12-character search text. The cursor is left on END, the search doesn't run, and the status line says to press END.
4. If the game ever drops the Ent. click (the search text is typed but the search doesn't run), note which game, size, and typing rate here: a pause before Ent. gets decided then.

**2026-12-21, the repo owner's checks.**

- The live check was run. Its Run search pictures show the last click on END and on Ent.: each ring turned red where the blue one was. Whether it ended in "All passed." wasn't recorded.
- By hand in MR2 DX, with Run search on, it works as expected for a short search text and a 12-character one.
- By hand in MR1 DX, with Run search on, a 12-character search text runs the search. A short one doesn't: in MR1 DX it takes two clicks on END to continue, and the tool clicks it once. The 12th character moves the cursor onto END by itself, which is why one click is enough after 12 characters.
- That's not a dropped click: the tool clicks END one interval after the last key whatever the length, and the 12-character run works. So a pause before Ent. wouldn't help. A click on END with the game's cursor elsewhere only moves the cursor onto it.
- Decided: in MR1 DX, Run search clicks END twice after a search text shorter than 12 characters, and once after 12. MR2 DX is unchanged. That's built in this ticket, since it's what makes the Ent. click work.

**2026-12-21, the second END click.**

- `Game` now answers how many Ent. clicks a search text needs to run the search: in MR1 DX, two after a short search text and one after 12 characters; in MR2 DX, one after a short search text and none after 12. The typist clicks that many on the same schedule, one interval apart.
- The `Game` and typist tests cover both games at both lengths, with the two END clicks one interval apart. All automated tests pass.
- The live check expects two END clicks after MR1 DX's short search text. Its blue Ent. ring is now wider than a click's red ring, so a click on Ent. shows red inside blue instead of covering it.
- `CLAUDE.md`, `GLOSSARY.md` (the **Ent.** entry), and the spec's Further Notes record the two clicks.
- Still to do by the repo owner: run the live check again, and redo step 1 of the hand check in MR1 DX. MR2 DX's results above stand, since nothing changed there.

**2026-12-21, the repo owner's status line check.**

- By hand in MR1 DX, the status line said "Check the monster field, then press END in the game." after Go. The tool shows that only with Run search off, so with the 12-character search text leaving the cursor on END (above), the Run search off criterion passed.

**2026-12-21, the repo owner's re-test with the two END clicks.**

- By hand in MR1 DX, with Run search on, it now works as expected for a short search text and a 12-character one. With MR2 DX's results above, both games' hand checks with Run search on passed.
- The "press END" status line above was seen on the build before the two END clicks. Nothing changed with Run search off, so it stands.
