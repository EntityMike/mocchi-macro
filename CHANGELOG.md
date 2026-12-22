# Changelog

What's changed in each release of Mocchi Macro, newest first.

## 1.2.0

The tool can now run the search for you.

- A new checkbox, "Press Ent. after" ("Press END after" in MR1 DX), has the tool press Ent. once it has typed the search text. It's off until you check it, and the tool remembers it between runs.
- Fixed: after a 12-character search text in MR1 DX, the status line said the game had moved on to the next screen when it was still waiting for END. It now says to press END.

### Known issues

- The tool finds the game window by its title alone, `MF` or `MF2`. Another window with the same title, such as File Explorer open on a folder named `MF2`, can get the clicks instead of the game.

## 1.1.0

New art throughout.

- A new mascot: Mocchi's hands at a keyboard, with an emoticon in a speech bubble showing how typing went.
- The About box has a new picture, which plays a short animation each time the box opens.
- The footer band is now a row of keycaps, laid out differently each time the tool starts.
- A new icon: an M keycap.

## 1.0.0

The first release.

- Types a search text into the on-screen keyboard of Monster Rancher 1 DX or Monster Rancher 2 DX, picked in a dropdown.
- Works with the game in a window of any size or fullscreen, at any Windows display scaling.
- A hotkey, Ctrl+Alt+Shift+M, brings the tool to the front from any program, ready to type the next search text. It falls back to Ctrl+Shift+F9 or Ctrl+Alt+Shift+F9 if another program has it.
- Stand-ins such as `@` for ○ type the keyboard's symbols.
- Holds the search text to the monster field's 12 characters, and drops characters the keyboard has no key for, with a note saying which.
- The typing rate can be set from 1 to 10 keys per second.
- Remembers the game and the typing rate between runs.
- The mascot shows how typing went, alongside the status line.
- An update notice says when a newer release is out.
- An About box, opened by the "?" button, says what the tool is and who made it, with links to help, support, and the game.
- One .exe, with nothing to install.
