# 03: The M keycap icon

Status: ready-for-agent

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

**The art, in `art/icon/`:**

- `icon-16.png`: the repo owner's 16 px M keycap (`icon-16.png` in their export folder). It's drawn in the middle of a 32×32 canvas, so crop it to 16×16. Check the crop has nothing outside it first.
- `icon-32.png`: a copy of `keycap-upper-m.png`, unchanged. It's already as centered as its 23 rows can be in 32.

**`art/icon/make-icon.cs`** reads those two PNGs and writes `art/icon/Mocchi.ico` with four images:

- 16: `icon-16.png` as it is
- 32: `icon-32.png` as it is
- 48: `icon-16.png` enlarged 3× without smoothing
- 256: `icon-32.png` enlarged 8× without smoothing, stored as PNG (the others as bitmaps, as now).

It writes byte-for-byte the same file on every run, and it refuses PNGs that aren't the expected size. Like `make-art.cs`, it's compiled with the C# 5 `csc.exe` that ships with .NET Framework, so it can't use newer syntax, and its header gives the commands to build and run it from the repo root in Git Bash. The ICO-writing code can be taken from `../make-art/make-art.cs`.

**The project.** Move the icon from `art/Mocchi.ico` to `art/icon/Mocchi.ico`: the main project's `ApplicationIcon` and its embedded icon resource both point at the new path. Update `MascotArt`'s header, which gives the old path, and `LoadIcon`'s comment, which mentions the hand-placed 16 px face.

**The tests.** `MascotArtTests`' `LoadIconGivesTheHandPlacedFaceAtSmallSize` checks pixels of the old face, so re-point it, and its name and comment, at a detail in the new 16 px M keycap that a shrunken 32 would blur.

**Docs.** In `CLAUDE.md`, "Regenerating the art" keeps its paragraph on re-exporting PNGs, and the paragraph about the archived script becomes how to remake the icon, pointing to `make-icon.cs`'s header. The art section says the icon is the only art that's generated, and no longer says any art came from the archived script.

## Acceptance criteria

- [ ] `art/icon/` holds `icon-16.png` (16×16), `icon-32.png`, `make-icon.cs`, and `Mocchi.ico`, and `art/Mocchi.ico` is gone.
- [ ] `Mocchi.ico` holds 16, 32, 48, and 256 px images, made as above.
- [ ] Running `make-icon.cs` twice gives the same bytes.
- [ ] `make-icon.cs` refuses a PNG of the wrong size.
- [ ] The built `.exe` shows the M keycap in Explorer, and the window shows it in its title bar and the taskbar.
- [ ] The repo owner checked the icon at real 100%, 125%, and 150% scaling.
- [ ] Deferred from ticket 01: at real 125% and 150% scaling, the mascot is crisp in every animation and the About box's picture is crisp. The animation viewer shows every animation at once, but check the About box itself too.
- [ ] Deferred from ticket 02: at real 125% and 150% scaling, the footer band is crisp, sits on the window's bottom edge, and nothing is cut off or overlapping except the last keycap at the right edge.
- [ ] The automated tests pass, including the re-pointed icon test in `MascotArtTests`.

## User stories covered

1, 6
