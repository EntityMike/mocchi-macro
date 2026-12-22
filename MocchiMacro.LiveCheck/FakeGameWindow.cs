// A window that passes for the game: it has the game window's title, and shows a screenshot of
// that game's keyboard, so a person can watch the cursor land on each key. Its client area is the
// reference size unless it's opened at another, and then it draws the screenshot the way the game
// draws its picture: scaled into the largest 16:9 area that fits, centered between black bars.
// It marks and records where each click lands, and does nothing else with it. It also marks, in
// blue, where the layout puts Ent. (END in MR1 DX), so a person can see by eye whether that
// position sits on the key, and whether a Go with Run search on ends with a click there.
// It stays on top of everything, so the typist's clicks can't reach another program.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace MocchiMacro.LiveCheck
{
    sealed class FakeGameWindow : Form
    {
        // The screenshots are 1602x927, the client area plus the window's border and title bar. The
        // key positions were measured from this part, so it's what shows in the picture.
        static readonly Rectangle ClientAreaInScreenshot =
            new Rectangle(1, 26, KeyboardLayout.ReferenceWidth, KeyboardLayout.ReferenceHeight);

        const int MarkRadius = 12;

        // Wider than a click's mark, so a click on Ent. shows as a red ring inside the blue one
        // rather than covering it.
        const int EnterMarkRadius = 20;
        const int ScreenMargin = 12;

        readonly Bitmap screenshot;
        readonly List<Point> clicks = new List<Point>();

        // Where Ent. is in the picture.
        readonly PointF enter;

        // A move asked for by MoveLeftAfterClicks, made once that many clicks are in. 0 means none.
        int moveAfterClicks, moveLeftPx;

        FakeGameWindow(Game game, Size clientSize)
        {
            screenshot = new Bitmap(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshots", game.WindowTitle + ".png"));
            Text = game.WindowTitle;
            ClientSize = clientSize;
            Picture = PictureIn(clientSize);
            enter = ToPicture(game.Layout.Enter);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = Color.Black;

            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(screen.Right - Width - ScreenMargin, screen.Top + (screen.Height - Height) / 2);
        }

        public static FakeGameWindow Open(Game game, ToolWindow tool) =>
            Open(game, tool, new Size(KeyboardLayout.ReferenceWidth, KeyboardLayout.ReferenceHeight));

        // Opens on its own thread, since a window needs a message loop running to take clicks. It's
        // brought to the front with a real click, because a program in the background can't just
        // take the front, and the tool sits to its left where it can be seen.
        public static FakeGameWindow Open(Game game, ToolWindow tool, Size clientSize)
        {
            FakeGameWindow window = null;
            using (var shown = new ManualResetEventSlim())
            {
                var messageLoop = new Thread(() =>
                {
                    window = new FakeGameWindow(game, clientSize);
                    window.Shown += (sender, e) => shown.Set();
                    Application.Run(window);
                });
                messageLoop.SetApartmentState(ApartmentState.STA);
                messageLoop.IsBackground = true;
                messageLoop.Start();
                shown.Wait();
            }

            Rectangle bounds = window.Bounds;
            tool.MoveTo(Math.Max(Screen.PrimaryScreen.WorkingArea.Left, bounds.Left - tool.WindowSize.Width - ScreenMargin), bounds.Top);

            ClickAt(new Point(bounds.Left + bounds.Width / 2, bounds.Top + bounds.Height / 2));
            var handle = (IntPtr)window.Invoke((Func<IntPtr>)(() => window.Handle));
            if (GetForegroundWindow() != handle)
            {
                throw new InvalidOperationException("The fake game window didn't come to the front.");
            }

            window.ClearClicks();
            return window;
        }

        // The game's 16:9 picture in the client area: all of it unless the window isn't 16:9.
        public Rectangle Picture { get; }

        public IReadOnlyList<Point> Clicks => (List<Point>)Invoke((Func<List<Point>>)(() => clicks.ToList()));

        // Also drops a move not yet made, so one asked for in a run that ended early can't carry
        // into the next.
        public void ClearClicks() => Invoke((Action)(() =>
        {
            clicks.Clear();
            moveAfterClicks = 0;
            Invalidate();
        }));

        // Made on the click itself, on this window's own thread, so the move falls between two of
        // the typist's clicks. Made from outside at some moment, it could fall in a click's settle,
        // after the typist read where the window was, and that press would rightly miss.
        public void MoveLeftAfterClicks(int clickCount, int leftPx) => Invoke((Action)(() =>
        {
            moveAfterClicks = clickCount;
            moveLeftPx = leftPx;
        }));

        public void Minimize() => Invoke((Action)(() => WindowState = FormWindowState.Minimized));

        // Windows lets only the thread whose window is in front give the front away, so it's given
        // from this window's own thread while this window is in front; from the check's thread it
        // was refused. The switch can lag the call, so this waits up to a second for it. Says
        // whether the other window got there.
        public bool GiveFrontTo(IntPtr otherWindow)
        {
            Invoke((Action)(() => SetForegroundWindow(otherWindow)));
            var clock = Stopwatch.StartNew();
            while (GetForegroundWindow() != otherWindow && clock.ElapsedMilliseconds < 1000)
            {
                Thread.Sleep(10);
            }

            return GetForegroundWindow() == otherWindow;
        }

        public void SaveMarkedPicture(string path) => Invoke((Action)(() =>
        {
            using (var picture = new Bitmap(ClientSize.Width, ClientSize.Height))
            {
                using (var graphics = Graphics.FromImage(picture))
                {
                    graphics.Clear(BackColor);
                    Draw(graphics);
                }

                picture.Save(path);
            }
        }));

        // Where a key's center, measured at the reference size, is in this window's picture.
        public PointF ToPicture(PointF key) => new PointF(
            Picture.Left + key.X * Picture.Width / KeyboardLayout.ReferenceWidth,
            Picture.Top + key.Y * Picture.Height / KeyboardLayout.ReferenceHeight);

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            clicks.Add(e.Location);
            if (moveAfterClicks > 0 && clicks.Count == moveAfterClicks)
            {
                Left -= moveLeftPx;
                moveAfterClicks = 0;
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Draw(e.Graphics);
        }

        void Draw(Graphics graphics)
        {
            graphics.DrawImage(screenshot, Picture, ClientAreaInScreenshot, GraphicsUnit.Pixel);
            using (var enterMark = new Pen(Color.Blue, 3))
            {
                graphics.DrawEllipse(enterMark, enter.X - EnterMarkRadius, enter.Y - EnterMarkRadius, EnterMarkRadius * 2, EnterMarkRadius * 2);
            }

            using (var mark = new Pen(Color.Red, 3))
            {
                foreach (Point click in clicks)
                {
                    graphics.DrawEllipse(mark, click.X - MarkRadius, click.Y - MarkRadius, MarkRadius * 2, MarkRadius * 2);
                }
            }
        }

        // The largest 16:9 area that fits in the client area, centered. Worked out here on its own,
        // not with the typist's code, so the check doesn't take the typist's word for where it is.
        static Rectangle PictureIn(Size client)
        {
            int width = Math.Min(client.Width, client.Height * KeyboardLayout.ReferenceWidth / KeyboardLayout.ReferenceHeight);
            int height = width * KeyboardLayout.ReferenceHeight / KeyboardLayout.ReferenceWidth;
            return new Rectangle((client.Width - width) / 2, (client.Height - height) / 2, width, height);
        }

        // Disposing comes from the check's thread, but a window can only be closed from its own.
        // Closing there also disposes it, which comes back here, and ends its message loop. So this
        // returns with the window gone and the game's title free for the next one.
        protected override void Dispose(bool disposing)
        {
            if (disposing && InvokeRequired)
            {
                Invoke((Action)Close);
                return;
            }
            if (disposing)
            {
                screenshot.Dispose();
            }

            base.Dispose(disposing);
        }

        static void ClickAt(Point screenPoint)
        {
            SetCursorPos(screenPoint.X, screenPoint.Y);
            Thread.Sleep(100);
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, IntPtr.Zero);
            Thread.Sleep(50);
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, IntPtr.Zero);
            Thread.Sleep(300);
        }

        // ---- Win32 interop (user32.dll) ----

        const uint MOUSEEVENTF_LEFTDOWN = 0x0002, MOUSEEVENTF_LEFTUP = 0x0004;

        [DllImport("user32.dll")] static extern bool SetCursorPos(int x, int y);
        [DllImport("user32.dll")] static extern void mouse_event(uint flags, int x, int y, uint data, IntPtr extraInfo);
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr window);
    }
}
