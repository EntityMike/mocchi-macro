// Footer band tests: with a seeded Random, the band comes out as wide as the row and 26 px tall,
// made of keycaps drawn pixel for pixel, 28 px apart, each raised 0–3 px and never the same as
// the one before it, and every keycap in the pool turns up sooner or later.
//
// The tests read the band back by its pixels: each 28 px slot must show exactly one keycap from
// the .exe's resources, unenlarged, at one of the four heights, with nothing else in the slot.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MocchiMacro.Tests
{
    [TestClass]
    public class FooterBandTests
    {
        // Every keycap PNG in art/png is a 32×32 canvas with the keycap drawn in this rectangle,
        // so a keycap is 26×23 once trimmed. With a 2 px gap, left edges are 28 px apart.
        static readonly Rectangle DrawnPart = new Rectangle(3, 4, 26, 23);
        const int Pitch = 28, BandHeight = 26, MaxRaise = 3;

        // 525 px is the window's width at 125% scaling: 18 whole keycaps and part of a 19th.
        [TestMethod]
        public void TheBandIsAsWideAsTheRowAnd26PxTall()
        {
            using (Bitmap band = FooterBand.Build(525, new Random(1)))
            {
                Assert.AreEqual(525, band.Width);
                Assert.AreEqual(BandHeight, band.Height);
            }
        }

        [TestMethod]
        public void KeycapsAreDrawnPixelForPixel28PxApartAndRaised0To3Px()
        {
            using (Bitmap band = FooterBand.Build(525, new Random(1)))
            {
                // ReadBand fails if any slot, the cut-off 19th included, isn't one keycap as drawn.
                Assert.AreEqual(18, ReadBand(band).Count);
            }
        }

        [TestMethod]
        public void NoKeycapIsTheSameAsTheOneBeforeIt()
        {
            foreach (List<Placed> keycaps in ManyBands())
            {
                for (int i = 1; i < keycaps.Count; i++)
                {
                    Assert.AreNotEqual(keycaps[i - 1].Name, keycaps[i].Name, "Keycaps " + (i - 1) + " and " + i);
                }
            }
        }

        // The pool is every keycap embedded in the .exe, so a new PNG joins it with no code change.
        [TestMethod]
        public void EveryKeycapAndEveryRaiseTurnsUp()
        {
            var placed = ManyBands().SelectMany(keycaps => keycaps).ToList();

            CollectionAssert.AreEquivalent(Keycaps.Value.Keys.ToList(), placed.Select(p => p.Name).Distinct().ToList());
            CollectionAssert.AreEquivalent(new[] { 0, 1, 2, 3 }, placed.Select(p => p.Raise).Distinct().ToList());
        }

        // 50 seeded bands of 100 whole keycaps each, 2,800 px wide. That's about 60 repeated
        // neighbors if picks could repeat, and each keycap about 60 times if every one can turn up.
        static IEnumerable<List<Placed>> ManyBands()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                using (Bitmap band = FooterBand.Build(100 * Pitch, new Random(seed)))
                {
                    yield return ReadBand(band);
                }
            }
        }

        // A keycap found in the band: its PNG's name, such as "keycap-upper-m.png", and how many
        // pixels it's raised above the band's bottom edge.
        struct Placed
        {
            public string Name;
            public int Raise;
        }

        // The whole keycaps in the band from left to right. The last slot's keycap, cut off at
        // the right edge, is checked against the keycaps' left parts but not returned, since
        // several keycaps can share a left part.
        static List<Placed> ReadBand(Bitmap band)
        {
            int[,] pixels = ReadPixels(band);
            var placed = new List<Placed>();
            for (int left = 0; left < band.Width; left += Pitch)
            {
                var matches = (from keycap in Keycaps.Value
                               from raise in Enumerable.Range(0, MaxRaise + 1)
                               where SlotShows(pixels, left, keycap.Value, raise)
                               select new Placed { Name = keycap.Key, Raise = raise }).ToList();

                Assert.AreNotEqual(0, matches.Count,
                    "The slot at x = " + left + " should show one keycap, unenlarged, raised 0–3 px.");
                if (left + DrawnPart.Width <= band.Width)
                {
                    Assert.AreEqual(1, matches.Count, "The slot at x = " + left + " is ambiguous.");
                    placed.Add(matches[0]);
                }
            }
            return placed;
        }

        // Whether the slot starting at left shows this keycap, raised this much, and nothing else:
        // the gap after it and the space above and below it are transparent.
        static bool SlotShows(int[,] band, int left, int[,] keycap, int raise)
        {
            int top = BandHeight - DrawnPart.Height - raise;
            int right = Math.Min(left + Pitch, band.GetLength(1));
            for (int y = 0; y < BandHeight; y++)
            {
                for (int x = left; x < right; x++)
                {
                    int kx = x - left, ky = y - top;
                    bool onKeycap = kx < DrawnPart.Width && ky >= 0 && ky < DrawnPart.Height;
                    if (!SamePixel(band[y, x], onKeycap ? keycap[ky, kx] : 0))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // Fully transparent pixels count as the same whatever color they carry.
        static bool SamePixel(int a, int b) => a == b || ((a >> 24) == 0 && (b >> 24) == 0);

        // Every keycap embedded in the .exe, by resource name, cropped to its drawn part.
        static readonly Lazy<Dictionary<string, int[,]>> Keycaps = new Lazy<Dictionary<string, int[,]>>(() =>
        {
            var assembly = typeof(FooterBand).Assembly;
            var keycaps = new Dictionary<string, int[,]>();
            foreach (string name in assembly.GetManifestResourceNames().Where(n => n.StartsWith("keycap-")))
            {
                using (Stream png = assembly.GetManifestResourceStream(name))
                using (var canvas = new Bitmap(png))
                using (Bitmap drawn = canvas.Clone(DrawnPart, PixelFormat.Format32bppArgb))
                {
                    keycaps.Add(name, ReadPixels(drawn));
                }
            }
            return keycaps;
        });

        // A bitmap's pixels as ARGB, indexed [y, x]. LockBits rather than GetPixel, which is too
        // slow for the many bands the pool test reads.
        static int[,] ReadPixels(Bitmap bitmap)
        {
            var area = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            BitmapData data = bitmap.LockBits(area, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                var row = new int[bitmap.Width];
                var pixels = new int[bitmap.Height, bitmap.Width];
                for (int y = 0; y < bitmap.Height; y++)
                {
                    Marshal.Copy(data.Scan0 + y * data.Stride, row, 0, bitmap.Width);
                    for (int x = 0; x < bitmap.Width; x++)
                    {
                        pixels[y, x] = row[x];
                    }
                }
                return pixels;
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }
    }
}
