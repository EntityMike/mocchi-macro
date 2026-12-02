// The footer band: a still row of pixel-art keycaps along the bottom of the window, picked at
// random each time it's built, never the same keycap twice in a row. The pool is every
// keycap-*.png embedded from art/png, so adding a keycap is just adding its PNG.
// Each keycap is trimmed to its drawn part and laid 2 px from the next, raised a random 0–3 px.
// They're drawn at 1×, unlike the mascot's 3×, and stay that size at every display scaling: at
// 3× too few fit in the row. The randomness is passed in, so the tests can seed it.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace MocchiMacro
{
    public static class FooterBand
    {
        // A keycap can be raised up to this many pixels, so the band is this much taller than one.
        const int MaxRaise = 3;

        // The transparent pixels between one keycap and the next.
        const int Gap = 2;

        // The band as one image, exactly the row's width.
        public static Bitmap Build(int width, Random random)
        {
            List<Bitmap> keycaps = LoadKeycaps();
            try
            {
                int bandHeight = keycaps.Max(keycap => keycap.Height) + MaxRaise;
                var band = new Bitmap(width, bandHeight);
                using (var graphics = Graphics.FromImage(band))
                {
                    // Laid from the left edge until the row is full; the last is cut off there.
                    int previous = -1;
                    for (int left = 0; left < width;)
                    {
                        // Never the same keycap as the one before it: after the first, pick among
                        // the others by skipping past the previous one's place in the pool.
                        int pick;
                        if (previous < 0)
                        {
                            pick = random.Next(keycaps.Count);
                        }
                        else
                        {
                            pick = random.Next(keycaps.Count - 1);
                            if (pick >= previous)
                            {
                                pick++;
                            }
                        }
                        previous = pick;

                        Bitmap keycap = keycaps[pick];
                        int raise = random.Next(MaxRaise + 1);

                        // A keycap raised 0 px sits on the band's bottom edge. It's drawn at its own
                        // pixel size, given outright: DrawImageUnscaled would scale by the bitmap's
                        // DPI, and the keycaps stay 1× at every display scaling.
                        graphics.DrawImage(keycap, left, bandHeight - keycap.Height - raise, keycap.Width, keycap.Height);
                        left += keycap.Width + Gap;
                    }
                }
                return band;
            }
            finally
            {
                foreach (Bitmap keycap in keycaps)
                {
                    keycap.Dispose();
                }
            }
        }

        // Every embedded keycap, trimmed to its drawn part: the PNGs are 32×32 canvases with the
        // keycap somewhere inside, and the spacing is between the drawn keycaps, not the canvases.
        static List<Bitmap> LoadKeycaps()
        {
            var assembly = typeof(FooterBand).Assembly;
            var keycaps = new List<Bitmap>();
            foreach (string name in assembly.GetManifestResourceNames().Where(n => n.StartsWith("keycap-")))
            {
                using (Stream png = assembly.GetManifestResourceStream(name))
                using (var canvas = new Bitmap(png))
                {
                    keycaps.Add(canvas.Clone(DrawnPart(canvas), PixelFormat.Format32bppArgb));
                }
            }
            return keycaps;
        }

        // The smallest rectangle holding every pixel that isn't fully transparent.
        static Rectangle DrawnPart(Bitmap canvas)
        {
            int left = canvas.Width, top = canvas.Height, right = -1, bottom = -1;
            for (int y = 0; y < canvas.Height; y++)
            {
                for (int x = 0; x < canvas.Width; x++)
                {
                    if (canvas.GetPixel(x, y).A != 0)
                    {
                        left = Math.Min(left, x);
                        top = Math.Min(top, y);
                        right = Math.Max(right, x);
                        bottom = Math.Max(bottom, y);
                    }
                }
            }
            return Rectangle.FromLTRB(left, top, right + 1, bottom + 1);
        }
    }
}
