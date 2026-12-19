# 02: Prove the Ent. click lands, in the live check and the real games

Status: ready-for-agent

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
- [ ] The live check's header and comments describe Run search.
- [ ] By hand in MR1 DX, END is clicked and the search runs for a short and a 12-character name, at two window sizes and in fullscreen.
- [ ] By hand in MR2 DX, Ent. is clicked and the search runs for a short name, and the 12-character name moves on with nothing clicked on the next screen, at two window sizes and in fullscreen.
- [ ] By hand with Run search off, MR1 DX with 12 characters leaves the cursor on END, and the status line says to press END.

## User stories covered

1, 5, 6, 8, 9
