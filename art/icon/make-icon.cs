// Packs the tool's icon, MocchiMacro.ico, from the two PNGs of its M key in this folder:
//
//   16 px   icon-16.png as it is (hand-drawn at this size)
//   32 px   icon-32.png as it is (the same picture as art/png/keycap-upper-m.png)
//   48 px   icon-16.png enlarged 3×, a whole multiple, so it stays crisp
//   256 px  icon-32.png enlarged 8×, stored as a PNG
//
// Enlarging never smooths: each pixel becomes a square block. It refuses PNGs that aren't
// 16×16 and 32×32, and running it again on unchanged PNGs gives byte-for-byte the same file.
//
// It's compiled with the C# 5 compiler that ships with .NET Framework, so nothing new is
// installed. From the repo root, in Git Bash:
//
//   mkdir -p art/icon/bin
//   /c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -r:System.Drawing.dll -out:art/icon/bin/make-icon.exe 'art\icon\make-icon.cs'
//   art/icon/bin/make-icon.exe art/icon
//
// csc misreads a forward-slash source path, so the source takes backslashes. The one argument
// is the folder holding the PNGs, where MocchiMacro.ico is written. art/icon/bin/ is git-ignored.

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

static class MakeIcon
{
    static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: make-icon.exe <icon folder>");
            return 1;
        }

        string iconFolder = args[0];
        try
        {
            Bitmap small = ReadPng(Path.Combine(iconFolder, "icon-16.png"), 16);
            Bitmap large = ReadPng(Path.Combine(iconFolder, "icon-32.png"), 32);
            byte[] icon = ToIcon(new[]
            {
                Enlarged(small, 1),
                Enlarged(large, 1),
                Enlarged(small, 3),
                Enlarged(large, 8),
            });
            File.WriteAllBytes(Path.Combine(iconFolder, "MocchiMacro.ico"), icon);
        }
        catch (IconException e)
        {
            Console.Error.WriteLine(e.Message);
            return 1;
        }
        return 0;
    }

    // The PNG is read fully into memory, so the file isn't left locked.
    static Bitmap ReadPng(string path, int size)
    {
        if (!File.Exists(path))
        {
            throw new IconException(path + ": not found");
        }

        using (var png = new Bitmap(path))
        {
            if (png.Width != size || png.Height != size)
            {
                throw new IconException(path + ": is " + png.Width + "x" + png.Height + ", not " + size + "x" + size);
            }

            return new Bitmap(png);
        }
    }

    // Each pixel becomes a scale × scale block, with no smoothing. Copying pixel by pixel, even
    // at 1×, gives every image the same 32-bit format whatever format the PNG was saved in.
    static Bitmap Enlarged(Bitmap image, int scale)
    {
        var enlarged = new Bitmap(image.Width * scale, image.Height * scale, PixelFormat.Format32bppArgb);
        // A new Bitmap takes the screen's DPI, which the 256 px PNG records, so the file would
        // differ between machines at different display scaling. Fix it at 96.
        enlarged.SetResolution(96, 96);
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                Color color = image.GetPixel(x, y);
                for (int dy = 0; dy < scale; dy++)
                {
                    for (int dx = 0; dx < scale; dx++)
                    {
                        enlarged.SetPixel(x * scale + dx, y * scale + dy, color);
                    }
                }
            }
        }
        return enlarged;
    }

    static byte[] ToPng(Bitmap bitmap)
    {
        using (var stream = new MemoryStream())
        {
            bitmap.Save(stream, ImageFormat.Png);
            return stream.ToArray();
        }
    }

    // An .ico is a directory of images. The 256 px image is stored as a PNG, as Windows
    // expects; the smaller ones as 32-bit bitmaps, which every Windows icon API reads.
    static byte[] ToIcon(Bitmap[] images)
    {
        var encodedImages = images.Select(image => image.Width == 256 ? ToPng(image) : ToIconBitmap(image)).ToList();

        using (var stream = new MemoryStream())
        using (var writer = new BinaryWriter(stream))
        {
            writer.Write((short)0);             // reserved
            writer.Write((short)1);             // type: icon
            writer.Write((short)images.Length);

            int offset = 6 + 16 * images.Length;
            for (int i = 0; i < images.Length; i++)
            {
                writer.Write((byte)(images[i].Width % 256));    // 0 means 256
                writer.Write((byte)(images[i].Height % 256));
                writer.Write((byte)0);          // color count, 0 for 32-bit
                writer.Write((byte)0);          // reserved
                writer.Write((short)1);         // color planes
                writer.Write((short)32);        // bits per pixel
                writer.Write(encodedImages[i].Length);
                writer.Write(offset);
                offset += encodedImages[i].Length;
            }
            foreach (byte[] bytes in encodedImages)
            {
                writer.Write(bytes);
            }

            writer.Flush();
            return stream.ToArray();
        }
    }

    // A BITMAPINFOHEADER, the BGRA pixels bottom row first, then a 1-bit AND mask that's set
    // where the pixel is transparent. The header's height counts both, so it's doubled.
    static byte[] ToIconBitmap(Bitmap image)
    {
        int size = image.Width;
        int maskRowBytes = (size + 31) / 32 * 4;

        using (var stream = new MemoryStream())
        using (var writer = new BinaryWriter(stream))
        {
            writer.Write(40);                   // header size
            writer.Write(size);
            writer.Write(size * 2);
            writer.Write((short)1);             // planes
            writer.Write((short)32);            // bits per pixel
            writer.Write(0);                    // no compression
            writer.Write(size * size * 4 + maskRowBytes * size);
            writer.Write(0);                    // horizontal resolution, unused
            writer.Write(0);                    // vertical resolution, unused
            writer.Write(0);                    // palette colors
            writer.Write(0);                    // important colors

            for (int y = size - 1; y >= 0; y--)
            {
                for (int x = 0; x < size; x++)
                {
                    Color pixel = image.GetPixel(x, y);
                    writer.Write(pixel.B);
                    writer.Write(pixel.G);
                    writer.Write(pixel.R);
                    writer.Write(pixel.A);
                }
            }

            for (int y = size - 1; y >= 0; y--)
            {
                byte[] mask = new byte[maskRowBytes];
                for (int x = 0; x < size; x++)
                {
                    if (image.GetPixel(x, y).A == 0)
                    {
                        mask[x / 8] |= (byte)(0x80 >> (x % 8));
                    }
                }

                writer.Write(mask);
            }

            writer.Flush();
            return stream.ToArray();
        }
    }

    class IconException : Exception
    {
        public IconException(string message) : base(message) { }
    }
}
