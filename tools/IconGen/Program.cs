using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

// Writes the three state icons the app swaps between at runtime. Default output is the
// repo's logo\ folder; pass a path to override.
string outDir = args.Length > 0
    ? args[0]
    : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "logo"));
Directory.CreateDirectory(outDir);

foreach ((string file, Color? wedge) in new (string, Color?)[]
{
    // Green: a selection window is open. Grey: running, waiting for the next one.
    // Empty dial: the timer is stopped, so the schedule means nothing right now.
    ("BlockWatch.ico", Art.Green),
    ("BlockWatch-waiting.ico", Art.Grey),
    ("BlockWatch-stopped.ico", null),
})
{
    var images = Art.Sizes.Select(s => Art.Render(s, wedge)).ToList();
    string path = Path.Combine(outDir, file);
    IcoWriter.Write(path, images);
    Console.WriteLine($"wrote {path} ({new FileInfo(path).Length:n0} bytes, {images.Count} sizes)");
    foreach (Bitmap b in images) b.Dispose();
}

static class Art
{
    public static readonly Color Green = Color.FromArgb(0, 176, 80);
    public static readonly Color Grey = Color.FromArgb(138, 138, 138);
    public static readonly Color Ink = Color.FromArgb(28, 28, 28);
    public static readonly Color Face = Color.FromArgb(250, 250, 250);

    public static readonly int[] Sizes = { 256, 128, 64, 48, 32, 24, 16 };

    /// <summary>
    /// The block schedule on a 60-minute dial: four wedges, one per selection window at
    /// :00/:15/:30/:45. Large sizes are true to scale (24 degrees = 4 of 15 minutes);
    /// small ones widen the wedge and thicken the ring, because below about 32px a true
    /// 24 degree wedge is thinner than the antialiasing and the mark washes out. A null
    /// wedge colour leaves the dial empty, which is the stopped state.
    /// </summary>
    public static Bitmap Render(int s, Color? wedgeColor)
    {
        (float wedge, float ring) = s >= 48 ? (24f, 0.060f)
                                  : s >= 32 ? (34f, 0.075f)
                                  : s >= 24 ? (45f, 0.090f)
                                            : (60f, 0.100f);

        var bmp = new Bitmap(s, s, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.Clear(Color.Transparent);

        // A pen is centred on the path it strokes, so half the ring width falls OUTSIDE
        // the ellipse's bounding box. Inset by that half-width plus a small transparent
        // margin, or the circle runs off the right and bottom edges of the canvas - which
        // is exactly what it did before this was worked out.
        float pen = MathF.Max(1f, s * ring);
        // The margin has a hard floor as well as a proportional term: antialiasing spreads
        // coverage roughly a pixel past the geometric edge, so a purely proportional
        // margin still lets the ring bleed off the canvas at 16 and 24px.
        float margin = MathF.Max(1.5f, s * 0.035f);
        float inset = margin + pen / 2f;
        float d = s - inset * 2f;
        var box = new RectangleF(inset, inset, d, d);

        using var face = new SolidBrush(Face);
        g.FillEllipse(face, box);

        if (wedgeColor is { } wc)
        {
            using var wb = new SolidBrush(wc);
            for (int i = 0; i < 4; i++)
            {
                // Each wedge STARTS on its quarter mark and sweeps clockwise, because a
                // selection window runs :00 to :04 - it does not straddle the mark. -90
                // is 12 o'clock in GDI+, where 0 degrees points right.
                g.FillPie(wb, box, -90 + i * 90, wedge);
            }
        }

        using var ringPen = new Pen(Ink, pen);
        g.DrawEllipse(ringPen, box);
        return bmp;
    }
}

/// <summary>
/// Minimal multi-resolution .ico writer. An icon file is a directory of independent
/// images, which is the point: every size is drawn natively at its own tuning rather
/// than resampled from one master.
/// </summary>
static class IcoWriter
{
    public static void Write(string path, IReadOnlyList<Bitmap> images)
    {
        using var fs = File.Create(path);
        using var w = new BinaryWriter(fs);

        // 256 goes in PNG-compressed - the convention at that size, and far smaller.
        // System.Drawing.Icon cannot select a 256 entry in either encoding (a limitation
        // of that class, not of the file); the Windows shell reads PNG entries natively.
        // Everything below 256 is an uncompressed 32bpp DIB, understood everywhere.
        var payloads = images.Select(b => b.Width >= 256 ? AsPng(b) : AsDib(b)).ToList();

        w.Write((ushort)0);
        w.Write((ushort)1);
        w.Write((ushort)images.Count);

        int offset = 6 + 16 * images.Count;
        for (int i = 0; i < images.Count; i++)
        {
            Bitmap b = images[i];
            w.Write((byte)(b.Width >= 256 ? 0 : b.Width));   // 0 means 256
            w.Write((byte)(b.Height >= 256 ? 0 : b.Height));
            w.Write((byte)0);
            w.Write((byte)0);
            w.Write((ushort)1);
            w.Write((ushort)32);
            w.Write(payloads[i].Length);
            w.Write(offset);
            offset += payloads[i].Length;
        }

        foreach (byte[] p in payloads) w.Write(p);
    }

    private static byte[] AsPng(Bitmap b)
    {
        using var ms = new MemoryStream();
        b.Save(ms, ImageFormat.Png);
        return ms.ToArray();
    }

    private static byte[] AsDib(Bitmap b)
    {
        int w = b.Width, h = b.Height;
        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);

        // BITMAPINFOHEADER. Height is doubled to cover the AND mask that follows.
        bw.Write(40);
        bw.Write(w);
        bw.Write(h * 2);
        bw.Write((ushort)1);
        bw.Write((ushort)32);
        bw.Write(0);
        bw.Write(w * h * 4);
        bw.Write(0); bw.Write(0); bw.Write(0); bw.Write(0);

        for (int y = h - 1; y >= 0; y--)          // DIB rows are bottom-up
        for (int x = 0; x < w; x++)
        {
            Color c = b.GetPixel(x, y);
            bw.Write(c.B); bw.Write(c.G); bw.Write(c.R); bw.Write(c.A);
        }

        // AND mask, all zero: the 32bpp alpha does the real work, but the mask must still
        // be present with rows padded to 4 bytes or the entry is malformed.
        bw.Write(new byte[((w + 31) / 32) * 4 * h]);
        return ms.ToArray();
    }
}
