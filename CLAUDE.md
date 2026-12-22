# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

A Windows tool that types monster names into Monster Rancher 1 & 2 DX's on-screen keyboard by clicking its keys with the mouse, so tournament organizers set up battles faster. It's a WinForms app on .NET Framework 4.8 that ships as a single `.exe`.

Use the words defined in `GLOSSARY.md` in code, comments, tickets, and commit messages.

## Commands

Run from the repo root in Git Bash.

```bash
# Build every project
dotnet build mocchi-macro.slnx

# Run every test (build first; the test project is its own executable)
MocchiMacro.Tests/bin/Debug/net48/MocchiMacro.Tests.exe

# Run one test class, or one test
MocchiMacro.Tests/bin/Debug/net48/MocchiMacro.Tests.exe --filter "ClassName~TypistTests"
MocchiMacro.Tests/bin/Debug/net48/MocchiMacro.Tests.exe --filter "Name=TypesTheMiddleDotAtItsKeyOnTheGrid"

# Run the tool
MocchiMacro/bin/Debug/MocchiMacro.exe

# Play every mascot animation, and the About box's art, side by side in a loop
MocchiMacro.AnimationViewer/bin/Debug/net48/MocchiMacro.AnimationViewer.exe
```

- `dotnet test` doesn't work here: the tests use MSTest's own runner (`EnableMSTestRunner`), which the .NET 10 SDK's `dotnet test` refuses without extra opt-in. Run the test `.exe` instead.
- There's no linter or formatter configured.

### The live check (don't run it unasked)

`MocchiMacro.LiveCheck/bin/Debug/net48/MocchiMacro.LiveCheck.exe` runs the real tool against a fake game window and checks where each click lands, over every key on both keyboards and, on MR2 DX, with the fake game window moved, minimized, and at other sizes. It also checks the mascot's frames and the window's status line. It takes over the mouse for about two minutes and fails if anything else touches the mouse or focus, so only a person starts it. It refuses to start while a real game is running. The header of `MocchiMacro.LiveCheck/Program.cs` says what it can and can't prove.

### Regenerating the art

There's nothing to regenerate for the mascot, the About box's art, or the footer band's keycaps: re-export the PNG from the pixel-art editor into `art/png/` under the same name, then build and look it over (the mascot and the About box's art in the animation viewer, the keycaps in the tool). A new frame name also needs its line in `MascotAnimation`. A new keycap needs nothing but its `keycap-*.png`.

The icon is the one piece that's generated. To change it, re-export `art/icon/icon-16.png` (cropped to 16×16) or copy a re-exported `keycap-upper-m.png` over `art/icon/icon-32.png`, which must stay the same picture, then remake `art/icon/MocchiMacro.ico` with `art/icon/make-icon.cs`, whose header gives the commands to build and run it. Commit the new `MocchiMacro.ico` with the PNGs.

### Releasing

`docs/releasing.md` has the steps. The release's tag must match `AssemblyVersion` as a plain version such as `1.1.0`, with no `v`, or the update notice never shows.

## Architecture

### Typing: `Typist` behind the `IGamePort` seam

`Typist` holds all the typing logic and reaches the game only through `IGamePort`. `User32GamePort` is the real one (user32.dll calls); `FakeGamePort` in the tests records clicks against a virtual clock, so the typist tests need no game and no real time. Anything that needs the window, mouse, or clock goes through the port, including waiting: `Typist` must never sleep or read time itself.

One Go: refuse text the keyboard can't type, find the game window by title, restore it if minimized, bring it to the front and confirm it got there, click BS 12 times to clear the monster field, then click each key. With Run search on, it then clicks Ent. on the same schedule, as many times as `Game.EntClicksToRunSearch` says: none once the search text has moved the game on by itself (12 characters in MR2 DX), and twice in MR1 DX, where a first click on END only moves the cursor onto it, unless the 12th character already put the cursor there. With Run search off, it never clicks Ent. Clicks are scheduled against the clock rather than by fixed gaps, and the client area is re-read before every click so typing follows a moved window.

### Key positions: one reference size

`KeyboardLayout` holds each game's key centers as measured in a 1600×900 picture (the screenshots in `docs/screenshots/`). `Typist` scales them to whatever the game window is now: it first finds the 16:9 picture inside the client area (fullscreen on a non-16:9 monitor has black bars), then scales into it. Layouts never hold screen coordinates.

`Game` ties a game's dropdown name, window title (`MF` / `MF2`), layout, Ent. key label, what its 12th character does, and how many clicks its Ent. takes together. Adding a game means a new `Game` and a new layout, nothing else.

Stand-ins (`@` for ○ and so on) are swapped by the search text box in `MainWindow`, not by `Typist`. `Typist` only ever sees characters that have keys, and refuses anything else as a guard.

### The window

`MainWindow` runs `Typist` off the UI thread with a fresh `User32GamePort` per Go, then turns the `TypingOutcome` into the status line and the mascot's reaction. It also owns the search text rules (12 characters, drop characters without a key), the saved settings, and the global hotkey (registered once at startup, with two fallbacks).

Settings are saved once on close, not on each change. Rapid rewrites of `user.config` got the tool suspended by anti-ransomware software.

### The art: exported PNGs to the mascot and the footer band

- The PNGs in `art/png/` and `art/icon/` are the source of truth (ADR 0009): the repo owner draws them in a pixel-art editor and exports them under the names the code uses, and they're committed as they are. Change them by re-exporting, never by editing the committed files. `art/README.md` has the art's terms.
- The main project embeds them as resources: the mascot's frames and the About box's art as `Mascot.<frame>.png`, the footer band's keycaps as `keycap-<name>.png`, and `MocchiMacro.ico`. `MascotArt` loads the frames and enlarges them 3× without smoothing.
- `MascotAnimation` picks the frame from the time passed in, with no clock or window of its own, for the mascot and for the About box's art. Their timings live only there. A test plays every animation through and loads each frame it names, so a missing or misspelled PNG fails a test rather than the window.
- `FooterBand` lays keycaps picked at random, never the same one twice in a row, into one image as wide as the footer row. The pool is every embedded `keycap-*` resource. Each is trimmed to its drawn part, drawn at 1× (unenlarged at every display scaling), laid 2 px from the next, and raised a random 0–3 px. It's built once at startup from a `Random` the window passes in; the tests pass a seeded one.
- The icon is the only art that's generated: `art/icon/make-icon.cs` packs `MocchiMacro.ico` from two exported PNGs of its M key, the hand-drawn 16 px `icon-16.png` and the 32 px `icon-32.png`, enlarging each by a whole multiple for the 48 and 256 px sizes. The `.exe` carries it as its application icon, and it's embedded too so the window can pick the 16 px image rather than a shrunken 32.

### Project constraints worth knowing

- **`MocchiMacro.csproj` is an old-style project.** A new `.cs` file isn't compiled until it has its own `<Compile Include="..." />` line. The other projects are SDK-style and pick files up by themselves.
- **C# 7.3** throughout (the .NET Framework 4.8 default): tuples are fine; nullable reference types, records, switch expressions, and `using` declarations aren't.
- **The tool ships as one `.exe`** with nothing next to it. Art is embedded, DPI awareness is declared in `app.manifest` rather than a config file, and no NuGet packages are referenced by the main project. Keep it that way.
- **DPI.** The tool is PerMonitorV2 aware so click points are real pixels. The window uses `AutoScaleMode.Dpi` and sets its font after `InitializeComponent`; comments in `MainWindow.cs` say what broke otherwise.

## Agent skills

### Issue tracker

Issues live as local markdown files under `.scratch/<feature-slug>/`. See `docs/agents/issue-tracker.md`.

### Triage labels

Default five triage roles, recorded as a `Status:` line in each ticket. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: one `GLOSSARY.md` + `docs/adr/` at the repo root. See `docs/agents/domain.md`.
