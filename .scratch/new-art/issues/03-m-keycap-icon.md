# 03: The M keycap icon

Status: resolved

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

**The art, in `art/icon/`:**

- `icon-16.png`: the repo owner's 16 px M keycap (`icon-16.png` in their export folder). It's drawn in the middle of a 32×32 canvas, so crop it to 16×16. Check the crop has nothing outside it first.
- `icon-32.png`: a copy of `keycap-upper-m.png`, unchanged. It's already as centered as its 23 rows can be in 32.

**`art/icon/make-icon.cs`** reads those two PNGs and writes `art/icon/MocchiMacro.ico` with four images:

- 16: `icon-16.png` as it is
- 32: `icon-32.png` as it is
- 48: `icon-16.png` enlarged 3× without smoothing
- 256: `icon-32.png` enlarged 8× without smoothing, stored as PNG (the others as bitmaps, as now).

It writes byte-for-byte the same file on every run, and it refuses PNGs that aren't the expected size. Like `make-art.cs`, it's compiled with the C# 5 `csc.exe` that ships with .NET Framework, so it can't use newer syntax, and its header gives the commands to build and run it from the repo root in Git Bash. The ICO-writing code can be taken from `../make-art/make-art.cs`.

**The project.** Move the icon from `art/Mocchi.ico` to `art/icon/MocchiMacro.ico`: the main project's `ApplicationIcon` and its embedded icon resource both point at the new path. Update `MascotArt`'s header, which gives the old path, and `LoadIcon`'s comment, which mentions the hand-placed 16 px face.

**The tests.** `MascotArtTests`' `LoadIconGivesTheHandPlacedFaceAtSmallSize` checks pixels of the old face, so re-point it, and its name and comment, at a detail in the new 16 px M keycap that a shrunken 32 would blur.

**Docs.** In `CLAUDE.md`, "Regenerating the art" keeps its paragraph on re-exporting PNGs, and the paragraph about the archived script becomes how to remake the icon, pointing to `make-icon.cs`'s header. The art section says the icon is the only art that's generated, and no longer says any art came from the archived script.

## Acceptance criteria

- [x] `art/icon/` holds `icon-16.png` (16×16), `icon-32.png`, `make-icon.cs`, and `MocchiMacro.ico`, and `art/Mocchi.ico` is gone.
- [x] `MocchiMacro.ico` holds 16, 32, 48, and 256 px images, made as above.
- [x] Running `make-icon.cs` twice gives the same bytes.
- [x] `make-icon.cs` refuses a PNG of the wrong size.
- [x] The built `.exe` shows the M keycap in Explorer, and the window shows it in its title bar and the taskbar.
- [x] The repo owner checked the icon at real 100%, 125%, and 150% scaling.
- [x] Deferred from ticket 01: at real 125% and 150% scaling, the mascot is crisp in every animation and the About box's picture is crisp. The animation viewer shows every animation at once, but check the About box itself too.
- [x] Deferred from ticket 02: at real 125% and 150% scaling, the footer band is crisp, sits on the window's bottom edge, and nothing is cut off or overlapping except the last keycap at the right edge.
- [x] The automated tests pass, including the re-pointed icon test in `MascotArtTests`.

## User stories covered

1, 6

## Comments

- 2026-12-02: checked the crop first. In the 32×32 export, the 16 px icon fills columns and rows 8–23, and every pixel outside them is transparent. The cropped `icon-16.png` matches those pixels exactly, and `icon-32.png` is `keycap-upper-m.png` byte for byte.
- 2026-12-02: checked `MocchiMacro.ico` after building `make-icon.cs` with its header's commands. It holds 16, 32, and 48 px bitmaps and a 256 px PNG, each matching its PNG enlarged 1×, 1×, 3×, and 8× pixel for pixel. A second run wrote the same bytes. Given a 32×32 `icon-16.png`, and then a 16×16 `icon-32.png`, it said which file was the wrong size, exited with 1, and wrote no `MocchiMacro.ico`.
- 2026-12-02: the re-pointed test, now `LoadIconGivesTheHandDrawnImageAtSmallSize`, failed on the old icon and passes on the new one. `TheExeCarriesTheEmbeddedIcon` passes too, so the built `.exe` carries the new icon. All 111 tests pass.
- 2026-12-02: checked the icon in Explorer, the title bar, and the taskbar at 100%, the only scaling either monitor here uses. The shell's icons for the built `.exe` at 16, 32, 48, and 256 px match the PNGs enlarged 1×, 1×, 3×, and 8× pixel for pixel. A script started the tool without touching the mouse, then ended it rather than closing it, so no settings were saved. The window's small and big icons are the 16 and 32 px images exactly, and its title bar shows the 16 px image pixel for pixel. Its taskbar button shows the M key at 24 px, which Windows shrinks from the 32, so it's a little soft but reads clearly.
- 2026-12-02: the repo owner checked everything at real 125% and 150% scaling, running the live check and the animation viewer at each: the icon, the mascot in every animation, the About box's picture, and the footer band. The live check compares each of the mascot's frames with `MascotAnimation` pixel for pixel, and the animation viewer shows every animation, the About box's included, side by side; the rest were the repo owner's own checks. With the 100% checks above, every criterion has passed.
- 2026-12-02: at review, the icon was renamed from `Mocchi.ico` to `MocchiMacro.ico`, after the tool, since it's no longer Mocchi's face. It rebuilt to the same bytes, and all 111 tests pass. The spec and this ticket now use the new name; mentions of the old `art/Mocchi.ico` stay.
