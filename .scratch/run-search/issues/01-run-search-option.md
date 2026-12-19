# 01: Add the Run search checkbox, and click Ent. after the search text

Status: resolved

Parent: [spec](../spec.md)

## What to build

**`Game`** learns what its 12th character does: in MR2 DX it moves the game on to the next screen, in MR1 DX it only moves the cursor onto END. `Game` answers whether a given search text moves the game on by itself, which is true only for 12 characters in MR2 DX.

**`Typist`** is given the `Game` in place of its keyboard layout, and told whether to run the search. When it is, and the search text doesn't move the game on by itself, it clicks Ent. (the layout's `Enter`) after the last key, as one more key on the same schedule: one typing-rate interval later, with the usual check before it and the client area re-read. When typing stops partway, Ent. is never clicked. `MainWindow` and the live check build the typist the new way.

**The window:**

- A checkbox on the hotkey label's row, right-aligned to the controls column under the game dropdown, without growing the window. It reads "Press " + the game's Ent. key label + " after" ("Press END after" in MR1 DX, "Press Ent. after" in MR2 DX), and is relabeled when the game changes.
- A `RunSearch` user setting, false by default, loaded at startup and saved on close with the others (ADR 0006).
- The checkbox is disabled while Go types.
- The status line's two Done messages stay word for word. "Done. The game has moved on to the next screen." is shown when the typist clicked Ent. or the search text moved the game on by itself; otherwise it's the "Check the monster field, then press …" message. That fixes MR1 DX with 12 characters, which today claims the game moved on.

**The tests:** the typist and `Game` tests the spec lists. The existing typist tests pass Run search off and keep passing unchanged otherwise.

**Docs and comments:** the README's how-to and its 12-characters note, `CLAUDE.md`'s typing section, and the headers of `Typist` and `MainWindow`, as the spec says. The live check's comments about Ent. are ticket 02's.

## Acceptance criteria

- [x] `Game` says a search text moves the game on by itself only for 12 characters in MR2 DX, and tests cover both games at 11 and 12 characters.
- [x] With Run search on, the typist clicks Ent. at its measured position one interval after the last key, in both games, except for 12 characters in MR2 DX. Tests cover each case.
- [x] With Run search off, Ent. is never clicked. With it on, Ent. isn't clicked when typing stops partway, and the outcome isn't Done when the game goes during the Ent. click. Tests cover these.
- [ ] The checkbox sits on the hotkey row, right-aligned, with its label in full for every hotkey text, at 100%, 125%, and 150% scaling, and the window is the same size as before.
- [x] The checkbox's label follows the game dropdown, it's disabled while Go types, and its state survives a restart of the tool.
- [x] The status line says the game moved on exactly when Ent. was clicked or MR2 DX's 12th character moved it on.
- [x] All automated tests pass.
- [x] The README, `CLAUDE.md`, and the `Typist` and `MainWindow` headers describe Run search and each game's 12th character correctly.

## User stories covered

1, 2, 3, 4, 5, 6, 7, 8, 9

## Comments

**2026-12-19, implementation checks.**

- All 125 automated tests pass, including the new `Game` and typist tests. With the 12th-character rule taken out of the typist, the MR2 DX 12-character test fails, so it guards the rule.
- The window was rendered at 100% scaling with the first two hotkeys held, so it fell back to the longest hotkey text, `Hotkey: Ctrl+Alt+Shift+F9` (145 px). The checkbox is 106 px ("Press END after") or 103 px ("Press Ent. after"), its right edge on the column's at 288 px, on the hotkey row, with a gap between them. The window is 420×196 as before. Its label followed the game dropdown in that render.
- Still to check by hand: the layout at 125% and 150% scaling, the checkbox disabled while Go types, its state surviving a restart, and the status line after a real Go. The status line's rule is in the code (`runSearch || game.SearchTextMovesGameOn(searchText)` on Done) but has no automated test.

**2026-12-19, the repo owner's checks.**

- In a live check run, the checkbox was disabled while Go typed, and the status line was correct.
- By hand, the checkbox's state survived a restart of the tool.
- The layout at 125% and 150% scaling won't be checked, so that criterion stays unticked; it was checked at 100% only (above).
