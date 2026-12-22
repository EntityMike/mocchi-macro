# Run search: an option to click Ent. after the search text

Status: resolved

## Problem Statement

Go stops before Ent., so the organizer can check the monster field and run the search themselves. That's a good default, but an organizer who trusts the tool still has to reach for the game and press Ent. after every name, which is one more step per battle.

The tool also gets the 12th character wrong for MR1 DX. It was built on the belief that in both games the 12th character moves the game on to the next screen, as Ent. does. That's true of MR2 DX only. In MR1 DX the 12th character just moves the game's cursor onto END, and END still has to be pressed. So today, after a 12-character name in MR1 DX, the status line says "Done. The game has moved on to the next screen." when the game is still waiting for END, and the README says there's no Ent. to press.

## Solution

**Run search** (see `GLOSSARY.md`) is a checkbox in the tool's window. Checked, Go clicks Ent. after the search text, so the search runs without the organizer pressing it. Unchecked, the default, Go stops before Ent. as it does today.

With Run search on, Go clicks Ent. after the last key in every case but one: MR2 DX with a 12-character search text, where the game has already moved on by itself and a click at Ent.'s spot would land on the next screen. MR1 DX with 12 characters does get the click, since its 12th character only moves the cursor onto END.

The loop for each search text with Run search on becomes:

hotkey → type the search text → Enter → the game is on the next screen → repeat

The status line keeps its two Done messages, but picks between them by whether the game ended up on the next screen, not by the search text's length alone. That also fixes the MR1 DX 12-character message.

## User Stories

1. As an organizer, I want the tool to press Ent. for me after it types the search text, so that the search runs without my reaching for the game.
2. As an organizer, I want that to be a checkbox that's off until I turn it on, so that the tool keeps letting me check the monster field first unless I choose otherwise.
3. As an organizer, I want the checkbox to name the key the way my game labels it, END in MR1 DX and Ent. in MR2 DX, so that I know which key it means.
4. As an organizer, I want the tool to remember whether the checkbox was on, so that I don't have to set it each time I start the tool.
5. As an organizer playing MR1 DX, I want a 12-character name to get its END press too, so that the search runs like it does for any other name.
6. As an organizer playing MR2 DX, I want the tool not to press Ent. after a 12-character name, so that it doesn't click on the next screen the game has already moved on to.
7. As an organizer, I want the tool never to press Ent. when typing stopped partway, so that a half-typed name never gets searched.
8. As an organizer, I want the status line to tell me whether the game has moved on or is waiting for me to press Ent., so that I know what to do next.
9. As an organizer playing MR1 DX with the checkbox off, I want a 12-character name to tell me to press END, so that I'm not told the game moved on when it didn't.

## Implementation Decisions

- **What the game does with the 12th character belongs to `Game`.** MR2 DX's 12th character moves the game on to the next screen; MR1 DX's only moves the cursor onto END. `Game` answers whether a given search text moves the game on by itself: true only for a 12-character search text in a game whose 12th character moves it on. The typist and the status line both ask that one question, so the rule lives in one place.
- **The typist clicks Ent.** `Typist` is told whether to run the search. When it is, and the search text doesn't move the game on by itself, it clicks Ent. after the last key.
  - `Typist` is given the `Game` in place of the keyboard layout alone, since it now needs the game's 12th-character rule as well as its layout. It still reaches the game only through `IGamePort`.
  - Ent. is clicked as one more key: one typing-rate interval after the last key, on the same schedule, with the same check before it that the game still exists and is in front, and the client area re-read for it. No extra pause. If the game turns out to drop it, that's found in the hand check, and a pause gets decided then.
  - Ent.'s position is the layouts' existing `Enter`, measured from the screenshots: MR1 DX's END at x 1242, y 710, and MR2 DX's Ent. one row below BS. Nothing has clicked either one in a real game yet.
  - If typing stops partway, Ent. is never reached, as no key after the stop is. When the game goes during the Ent. click, the existing check after the last click reports it, so the outcome isn't Done.
- **The checkbox.**
  - On the hotkey label's row, right-aligned to the controls column so it lines up under the game dropdown. The window doesn't grow. The longest hotkey text, `Hotkey: Ctrl+Alt+Shift+F9`, measures 145 px at 100% scaling, and the checkbox about 107 px, which fits the 288 px column with room to spare.
  - Labeled "Press END after" in MR1 DX and "Press Ent. after" in MR2 DX, from the game's Ent. key label, and relabeled when the game dropdown changes. "Press END after typing" was the first choice but is about 7 px too wide for the row.
  - Unchecked by default. One setting for both games, `RunSearch`, saved when the window closes with the typing rate and the game (ADR 0006), not on each click.
  - Disabled while Go types, like the other inputs.
- **The status line.** The two Done messages stay as they are. "Done. The game has moved on to the next screen." is shown when the tool clicked Ent. or the search text moved the game on by itself. Otherwise it's "Done. Check the monster field, then press END in the game." (or Ent.). The mascot plays success on Done either way, as now.
- **The hotkey is unchanged.** It brings the window up with the search text selected; Enter or Go types, and with Run search on, also runs the search.
- **Docs and comments.**
  - The README's how-to says the tool presses Ent. for you if you check the box, and the 12-characters note gives each game's behavior.
  - `CLAUDE.md`'s typing section no longer says the typist never clicks Ent.
  - The headers of `Typist`, `MainWindow`, and the live check, and the live check's comments about the blue Ent. ring, are reworded to match.
- **No ADR.** The option is a checkbox and a few lines of code, so it's cheap to change. The 12th-character difference is a fact about the games, recorded in `GLOSSARY.md`.

## Testing Decisions

- **Typist tests**, against `FakeGamePort`:
  - With Run search on and a short search text, the last click is Ent. at its measured position, one interval after the last key, in both games.
  - With Run search on and 12 characters, MR1 DX clicks END last, and MR2 DX clicks no Ent.
  - With Run search off, Ent. is never clicked, at any length, in either game. The existing tests cover this once they pass Run search off.
  - With Run search on, when the game closes or leaves the front partway through, Ent. isn't clicked.
  - When the game goes during the Ent. click, the outcome isn't Done.
- **`Game` tests:** whether a search text moves the game on by itself, for both games at 11 and 12 characters.
- **The live check** (run by the repo owner) gets Go runs with Run search on: in each game, a short search text ends with a click on the blue Ent. ring, and MR1 DX's 12-character run clicks END last while MR2 DX's doesn't. It checks the status line after each, and that MR1 DX with Run search off and 12 characters says to press END. It also checks the checkbox's label follows the game.
- **By hand in the real games**, since nothing has clicked Ent. in either one yet: with Run search on, a short name and a 12-character name in each game, in a window at two sizes and in fullscreen. The search runs each time, and in MR2 DX the 12-character name doesn't click anything on the next screen. With Run search off, MR1 DX with 12 characters leaves the cursor on END and the status line says to press END. The checkbox's state survives a restart of the tool.

## Out of Scope

- A pause before Ent., unless the hand check shows the game needs one.
- A separate Run search setting per game.
- Anything after the search runs, such as picking a monster from the results.
- The changelog entry, which is written at release time (`docs/releasing.md`).

## Further Notes

- Decided in a grilling session on 2026-12-19. `GLOSSARY.md` gained **Run search** then, and its **Monster field** entry was corrected: the 12th character moves the game on in MR2 DX only.
- Earlier specs (main-window, mr1-support) kept Ent. in the layouts "so a later ticket can use it." This is that ticket.
- Changed on 2026-12-21, after the hand check in ticket 02: MR1 DX's END takes two clicks, since a first click only moves the game's cursor onto it. So Run search clicks END twice in MR1 DX, or once after 12 characters, which leave the cursor on END. `Game` answers how many Ent. clicks a search text needs. No pause was needed.
