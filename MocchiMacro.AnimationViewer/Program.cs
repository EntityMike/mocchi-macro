// The animation viewer: one window that plays every mascot animation, and the About box's art,
// side by side at their real speeds, over and over. It's for looking a change to the art or the
// timings over without typing anything or opening the About box. The frames and timings come from
// MocchiMacro itself (MascotArt and MascotAnimation), so it shows exactly what the tool would,
// at the same 3× size.
//
// Run it from the repo root in Git Bash:
//   dotnet build mocchi-macro.slnx
//   MocchiMacro.AnimationViewer/bin/Debug/net48/MocchiMacro.AnimationViewer.exe
//
// Idle and typing loop as they do in the tool. Success and error play as they do after a Go, rise
// to sink, then idle shows for a second before they play again. The About box's art plays once,
// holds "OK" for two seconds, and starts over. Under each picture is the frame showing, so a
// frame that looks wrong can be found by name in art/png.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MocchiMacro.AnimationViewer
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Per-monitor aware, as the tool is through its manifest, so each frame's pixels are the
            // screen's own at any display scaling rather than stretched by Windows. It has to come
            // before any window exists.
            SetProcessDpiAwarenessContext(PerMonitorAwareV2);

            Application.EnableVisualStyles();
            Application.Run(new ViewerWindow());
        }

        static readonly IntPtr PerMonitorAwareV2 = new IntPtr(-4);

        [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr context);
    }

    class ViewerWindow : Form
    {
        // How long idle shows between one play of a reaction and the next, and how long the About
        // box's "OK" stays before it starts over.
        const int ReactionPauseMs = 1000, AboutHoldMs = 2000;

        readonly Stopwatch clock = Stopwatch.StartNew();
        // As often as the tool's mascot timer ticks.
        readonly Timer timer = new Timer { Interval = 30 };
        readonly Dictionary<string, Bitmap> frames = new Dictionary<string, Bitmap>();
        readonly List<(Func<long, string> FrameAt, PictureBox Picture, Label FrameName)> panels =
            new List<(Func<long, string>, PictureBox, Label)>();

        public ViewerWindow()
        {
            Text = "Mocchi Macro animations";
            Icon = MascotArt.LoadIcon();
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Padding = new Padding(8) };

            // Idle and typing loop by themselves.
            var idle = new MascotAnimation();
            var typing = new MascotAnimation();
            typing.PlayTyping(0);
            AddPanel(row, "Idle", idle.FrameAt);
            AddPanel(row, "Typing", typing.FrameAt);
            AddPanel(row, "Success", Replayed(mascot => mascot.PlaySuccess(0), MascotAnimation.SuccessToIdleMs + ReactionPauseMs));
            AddPanel(row, "Error", Replayed(mascot => mascot.PlayError(0), MascotAnimation.ErrorToIdleMs + ReactionPauseMs));
            AddPanel(row, "About box", ms => MascotAnimation.AboutFrameAt(ms % (MascotAnimation.AboutToOkMs + AboutHoldMs)));
            Controls.Add(row);

            ShowFrames();
            timer.Tick += (sender, e) => ShowFrames();
            timer.Start();
            FormClosed += (sender, e) => timer.Dispose();
        }

        // A reaction played from its start, then idle, starting over every everyMs.
        static Func<long, string> Replayed(Action<MascotAnimation> play, int everyMs)
        {
            var mascot = new MascotAnimation();
            play(mascot);
            return ms => mascot.FrameAt(ms % everyMs);
        }

        void AddPanel(Control row, string title, Func<long, string> frameAt)
        {
            var picture = new PictureBox { SizeMode = PictureBoxSizeMode.AutoSize };
            var frameName = new Label { AutoSize = true };
            var column = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                Margin = new Padding(8),
            };
            column.Controls.Add(new Label { Text = title, AutoSize = true, Font = new Font(Font, FontStyle.Bold) });
            column.Controls.Add(picture);
            column.Controls.Add(frameName);
            row.Controls.Add(column);
            panels.Add((frameAt, picture, frameName));
        }

        // Each frame is enlarged once and kept, as the tool's windows do. Most ticks land on the
        // frames already showing, and those don't repaint.
        void ShowFrames()
        {
            long nowMs = clock.ElapsedMilliseconds;
            foreach ((Func<long, string> frameAt, PictureBox picture, Label frameName) in panels)
            {
                string name = frameAt(nowMs);
                if (!frames.TryGetValue(name, out Bitmap frame))
                {
                    frame = MascotArt.LoadFrame(name);
                    frames[name] = frame;
                }
                if (picture.Image != frame)
                {
                    picture.Image = frame;
                    frameName.Text = name;
                }
            }
        }
    }
}
