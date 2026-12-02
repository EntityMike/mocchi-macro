// Mascot art tests: a frame comes out of the .exe at 96 px, with its pixels enlarged into sharp,
// square blocks, and the icon is embedded for the window and set on the .exe itself.

using System;
using System.Collections.Generic;
using System.Drawing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MocchiMacro.Tests
{
    [TestClass]
    public class MascotArtTests
    {
        // Checked against art/png/idle-1.png. The left hand's first fingernail is one pixel at
        // column 6, row 21, with outline to its left, right, and top and skin below, so smoothing
        // or a half-pixel shift would change its block or the pixels just outside it.
        [TestMethod]
        public void LoadFrameEnlargesEachPixelIntoASharpSquareBlock()
        {
            const int blockSize = 3;
            var nail = Color.FromArgb(0xD8, 0xA0, 0x66);
            var outline = Color.FromArgb(0x00, 0x00, 0x00);
            var skin = Color.FromArgb(0xED, 0xC3, 0x9A);

            using (Bitmap frame = MascotArt.LoadFrame("idle-1"))
            {
                Assert.AreEqual(96, frame.Width);
                Assert.AreEqual(96, frame.Height);
                Assert.AreEqual(0, frame.GetPixel(0, 0).A, "The corner should be transparent.");

                int left = 6 * blockSize, top = 21 * blockSize;
                for (int y = top; y < top + blockSize; y++)
                {
                    for (int x = left; x < left + blockSize; x++)
                    {
                        AssertPixel(nail, frame, x, y);
                    }
                }

                AssertPixel(outline, frame, left - 1, top);
                AssertPixel(outline, frame, left + blockSize, top);
                AssertPixel(outline, frame, left, top - 1);
                AssertPixel(skin, frame, left, top + blockSize);
            }
        }

        // Every frame MascotAnimation can name, found by playing each animation through, the
        // About box's included, is embedded, so a misspelled or missing PNG fails here rather
        // than crashing a window.
        [TestMethod]
        public void EveryFrameTheWindowsShowIsEmbedded()
        {
            var names = new SortedSet<string>();
            for (long ms = 0; ms < 10000; ms++)
            {
                names.Add(MascotAnimation.AboutFrameAt(ms));
            }

            var plays = new List<Action<MascotAnimation>>
            {
                mascot => { },
                mascot => mascot.PlayTyping(0),
                mascot => mascot.PlaySuccess(0),
                mascot => mascot.PlayError(0),
            };
            foreach (Action<MascotAnimation> play in plays)
            {
                var mascot = new MascotAnimation();
                play(mascot);
                // Long enough for every animation to go all the way round, holds included.
                for (long ms = 0; ms < 10000; ms++)
                {
                    names.Add(mascot.FrameAt(ms));
                }
            }

            foreach (string name in names)
            {
                using (Bitmap frame = MascotArt.LoadFrame(name))
                {
                    Assert.AreEqual(96, frame.Width, name);
                }
            }
        }

        // Checked against art/icon/icon-16.png. The M's left stroke and its middle are black,
        // one white pixel apart at row 4 (column 6), so an M shrunk from the 32 px image would
        // blur the gap into gray. The 16 px image fills its square, so its corner is black, not
        // transparent.
        [TestMethod]
        public void LoadIconGivesTheHandDrawnImageAtSmallSize()
        {
            var black = Color.FromArgb(0x00, 0x00, 0x00);
            var white = Color.FromArgb(0xFF, 0xFF, 0xFF);

            using (Icon icon = MascotArt.LoadIcon())
            using (var small = new Icon(icon, 16, 16))
            using (var image = small.ToBitmap())
            {
                Assert.AreEqual(16, image.Width);
                Assert.AreEqual(16, image.Height);
                AssertPixel(black, image, 0, 0);
                AssertPixel(white, image, 6, 4);
                AssertPixel(black, image, 5, 4);
                AssertPixel(black, image, 7, 4);
            }
        }

        // An .exe with no icon of its own gets Windows' generic one, which wouldn't match. The
        // embedded icon is asked for at the size Windows returned, which can vary with scaling.
        [TestMethod]
        public void TheExeCarriesTheEmbeddedIcon()
        {
            using (var exeIcon = Icon.ExtractAssociatedIcon(typeof(MascotArt).Assembly.Location))
            using (var exeFace = exeIcon.ToBitmap())
            using (Icon embeddedIcon = MascotArt.LoadIcon())
            using (var embeddedAtExeSize = new Icon(embeddedIcon, exeFace.Size))
            using (var embeddedFace = embeddedAtExeSize.ToBitmap())
            {
                for (int y = 0; y < exeFace.Height; y++)
                {
                    for (int x = 0; x < exeFace.Width; x++)
                    {
                        // A fully transparent pixel's color can't be seen, and Windows doesn't keep it.
                        if (exeFace.GetPixel(x, y).A == 0 && embeddedFace.GetPixel(x, y).A == 0)
                        {
                            continue;
                        }

                        AssertPixel(embeddedFace.GetPixel(x, y), exeFace, x, y);
                    }
                }
            }
        }

        static void AssertPixel(Color expected, Bitmap bitmap, int x, int y)
        {
            Assert.AreEqual(expected.ToArgb(), bitmap.GetPixel(x, y).ToArgb(), "Pixel at " + x + ", " + y);
        }
    }
}
