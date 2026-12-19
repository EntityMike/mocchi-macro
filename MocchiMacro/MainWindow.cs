// The tool's window: a search text box and a Go button that types the search text into
// the game's monster field, a typing rate box that sets how many keys per second Go clicks,
// a game dropdown that picks which game Go types into, MR1 DX or MR2 DX, and the Run search
// checkbox, which has Go click Ent. after the search text so the search runs. The checkbox is
// labeled with the selected game's name for Ent., such as "Press END after" in MR1 DX. The
// typing rate, the game, and Run search are saved in the user settings when the window closes
// and restored at startup. Switching games clears the search text box.
// The search text box swaps stand-ins such as '@' for the symbol keys they stand for, holds
// at most 12 characters, and drops any character the selected game's keyboard has no key for,
// with a note under it naming what was dropped or saying the text was cut to 12. Its tooltip
// lists the stand-ins you can type in the selected game. Enter in it runs Go. While Go types,
// it, both boxes, the dropdown, and the checkbox are disabled; then a status line between the
// search text and the typing rate says how typing went, including whether the game has moved
// on to the next screen or is waiting for the organizer to press Ent.
// The hotkey brings the window to the front from any program with the search text selected,
// so the organizer can type the next one over it. It's Ctrl+Alt+Shift+M, or a fallback when
// another program already has that, or none when all three are taken; a label under the
// typing rate shows which, and the status line says so at startup when it isn't the default.
// The Run search checkbox shares that label's row, right-aligned under the game dropdown.
// The mascot stands to the left of the controls and reacts to Go: its hands type in a loop
// while Go types, then it plays success if the outcome is Done and error otherwise, including
// an empty box. Startup messages don't make it play error, since that's only about Go.
// The title bar shows the tool's version, such as "Mocchi Macro 1.0.0".
// A footer row along the bottom shows the footer band, a still row of pixel-art keycaps picked
// at random, so each start has its own row. At startup the tool asks GitHub for its latest
// release; if it's newer, the update notice, a link to the releases page, takes the band's place.
// A small "?" button in the top-left corner, above the mascot, opens the About box.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using MocchiMacro.Properties;

namespace MocchiMacro
{
    public partial class MainWindow : Form
    {
        // The monster field holds at most 12 characters.
        const int MaxSearchTextLength = 12;

        public MainWindow()
        {
            InitializeComponent();

            // Set here, after InitializeComponent, not in the designer. A form font set while
            // WinForms still has scaling to do makes the fixed-size labels scale twice above 100%,
            // and the oversized status line then covers the game dropdown. The designer's view
            // shows the default font as a result.
            Font = new Font("Segoe UI", 9F);

            // "Mocchi Macro 1.0.0", read from the .exe's file details rather than written out.
            Text = ToolDetails.NameAndVersion;

            // For the title bar, taskbar, and Alt+Tab. The .exe's own icon doesn't reach these:
            // without this the window shows WinForms' default icon.
            Icon = MascotArt.LoadIcon();

            // Clamped so a hand-edited settings file can't push the box out of its range,
            // which would throw.
            typingRateBox.Value = Math.Max(typingRateBox.Minimum,
                Math.Min(typingRateBox.Maximum, Settings.Default.TypingRate));

            // Most organizers play MR2 DX, so it's the default, and it also stands in for a saved
            // game that isn't one of ours, such as a hand-edited one, rather than throwing.
            // Selecting the game also sets the tooltip, below.
            gameBox.Items.AddRange(Game.All.ToArray());
            gameBox.SelectedItem = Game.All.FirstOrDefault(g => g.Name == Settings.Default.Game) ?? Game.Mr2Dx;

            runSearchBox.Checked = Settings.Default.RunSearch;

            LayOutAroundMascot();
        }

        // By now WinForms has scaled the designer's layout for the display, but the mascot keeps
        // its fixed size at every scaling. So the mascot's area takes the frame's real size here,
        // and the controls and the window follow it to keep the margins even.
        // That scaling is AutoScaleMode.Dpi, not the usual Font, which left the controls too small
        // for Segoe UI's text above 100%.
        void LayOutAroundMascot()
        {
            int margin = mascotBox.Left;
            ShowMascotFrame();
            controlsColumn.Left = mascotBox.Right + margin;
            ClientSize = new Size(controlsColumn.Right + margin, ClientSize.Height);
            mascotBox.Top = (footerRow.Top - mascotBox.Height) / 2;
            ShowFooterBand();
        }

        // The footer row is docked along the window's bottom, so it grows with the window at
        // higher scaling (39 px tall at 150%), while the band's keycaps stay at their own pixel
        // size, 26 px tall. The band sits on the row's bottom edge, so the lowest keycaps meet
        // the bottom of the window. It's built once, as wide as the row, now the window has its
        // final width, from a fresh Random so each start has its own row.
        void ShowFooterBand()
        {
            footerBand.Image = FooterBand.Build(footerRow.Width, new Random());
            footerBand.Bounds = new Rectangle(0, footerRow.Height - footerBand.Image.Height,
                footerRow.Width, footerBand.Image.Height);
        }

        // Once per start, after the window is set up. The window opens and works at once, and
        // only swaps the band for the update notice when the answer comes, so a slow or missing
        // answer changes nothing.
        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Task.Run, not just the async call: on .NET Framework, the start of an HttpClient
            // request (finding a proxy, looking up the address) runs on the calling thread before
            // its first await, which could hold up the window for seconds.
            Version newer = await Task.Run(() => UpdateCheck.FindNewerReleaseAsync(ToolDetails.Version));
            if (newer == null || IsDisposed)
            {
                return;
            }

            // The whole text is the link, a bigger target with nothing in it that reads as plain
            // text. The row keeps its size, so the window doesn't change.
            footerBand.Visible = false;
            updateNoticeLink.Text = "Version " + newer + " is out: download";
            updateNoticeLink.LinkArea = new LinkArea(0, updateNoticeLink.Text.Length);
            updateNoticeLink.Visible = true;
        }

        // Opens the releases page in the default browser. The link stays, in case the organizer
        // closes the page before downloading.
        void UpdateNoticeLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            WebLink.Open(UpdateCheck.LatestReleasePageUrl);
        }

        // The About box while it's open, so the hotkey can close it.
        AboutBox openAboutBox;

        // Modal, so Go can't start typing behind it.
        void AboutButton_Click(object sender, EventArgs e)
        {
            using (var aboutBox = new AboutBox())
            {
                openAboutBox = aboutBox;
                aboutBox.ShowDialog(this);
                openAboutBox = null;
            }
        }

        readonly MascotAnimation mascotAnimation = new MascotAnimation();

        // Starts with the animation, whose idle counts from time 0.
        readonly Stopwatch mascotClock = Stopwatch.StartNew();

        // Each frame is enlarged once and kept, rather than again on every showing.
        readonly Dictionary<string, Bitmap> mascotFrames = new Dictionary<string, Bitmap>();

        long MascotNowMs => mascotClock.ElapsedMilliseconds;

        void MascotTimer_Tick(object sender, EventArgs e)
        {
            ShowMascotFrame();
        }

        // Most ticks land on the frame already showing, and those don't repaint.
        void ShowMascotFrame()
        {
            string name = mascotAnimation.FrameAt(MascotNowMs);
            if (!mascotFrames.TryGetValue(name, out Bitmap frame))
            {
                frame = MascotArt.LoadFrame(name);
                mascotFrames[name] = frame;
            }
            if (mascotBox.Image != frame)
            {
                mascotBox.Image = frame;
            }
        }

        Game SelectedGame => (Game)gameBox.SelectedItem;

        // So only a real switch clears the search text box.
        Game lastSelectedGame;

        void GameBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // The dropdown can raise this without the game changing, such as when the organizer
            // picks the game that's already selected; that mustn't clear the search text box.
            if (SelectedGame == lastSelectedGame)
            {
                return;
            }

            lastSelectedGame = SelectedGame;

            // Saved with the typing rate, on close.
            Settings.Default.Game = SelectedGame.Name;

            // A switch means starting over with the other game's monster names, so the old text
            // is cleared rather than left to be sent to the wrong game. The note is cleared here
            // too, not left to TextChanged: a box already emptied by dropping raises no
            // TextChanged on Clear, and would keep its note. The status line stays.
            searchTextBox.Clear();
            droppedNoteLabel.Text = "";

            // Lists the selected game's stand-ins, such as "@ ○", so the organizer can find them
            // by hovering. Only the ASCII ones: the Japanese middle dot isn't on an ordinary
            // keyboard, only pasted.
            searchTextToolTip.SetToolTip(searchTextBox, string.Join("   ", SelectedGame.Layout.StandIns
                .Where(s => s.StandIn < 128).Select(s => s.StandIn + " " + s.Symbol)));

            // Named the way the game labels Ent., so the organizer knows which key it means. The
            // box sizes itself to its text, so it's lined up with the column's right edge again,
            // under the dropdown. Keep the label short: it shares the row with the hotkey label,
            // which can be as long as "Hotkey: Ctrl+Alt+Shift+F9".
            runSearchBox.Text = "Press " + SelectedGame.EntKeyLabel + " after";
            runSearchBox.Left = controlsColumn.ClientSize.Width - runSearchBox.Width;
        }

        void RunSearchBox_CheckedChanged(object sender, EventArgs e)
        {
            // Saved with the typing rate, on close.
            Settings.Default.RunSearch = runSearchBox.Checked;
        }

        async void GoButton_Click(object sender, EventArgs e)
        {
            // With nothing to type, Go would only clear the monster field.
            if (searchTextBox.TextLength == 0)
            {
                ShowStatus("Type a search text first.", ErrorColor);
                mascotAnimation.PlayError(MascotNowMs);
                return;
            }

            string searchText = searchTextBox.Text;
            int typingRate = (int)typingRateBox.Value;
            Game game = SelectedGame;
            bool runSearch = runSearchBox.Checked;

            // Disabled so a second Go can't start typing on top of the first.
            SetInputsEnabled(false);
            ShowStatus("Typing...", SystemColors.ControlText);
            mascotAnimation.PlayTyping(MascotNowMs);
            try
            {
                // Typing takes seconds, so it runs off the UI thread to keep the window responsive.
                TypingOutcome outcome = await Task.Run(
                    () => new Typist(new User32GamePort(game.WindowTitle), game).Type(searchText, typingRate, runSearch));
                string description = DescribeOutcome(outcome, game, searchText, runSearch);
                if (outcome == TypingOutcome.Done)
                {
                    ShowStatus(description, SuccessColor);
                    mascotAnimation.PlaySuccess(MascotNowMs);
                }
                else
                {
                    ShowStatus(description, ErrorColor);
                    mascotAnimation.PlayError(MascotNowMs);
                }
            }
            finally
            {
                SetInputsEnabled(true);
            }
        }

        // Errors use the dropped-characters note's red, so red means one thing across the window.
        // Success is a dark green, about as easy to read on the window's gray as that red.
        Color ErrorColor => droppedNoteLabel.ForeColor;
        static readonly Color SuccessColor = Color.DarkGreen;

        void ShowStatus(string text, Color color)
        {
            statusLabel.Text = text;
            statusLabel.ForeColor = color;
        }

        void SetInputsEnabled(bool enabled)
        {
            goButton.Enabled = enabled;
            searchTextBox.Enabled = enabled;
            typingRateBox.Enabled = enabled;
            gameBox.Enabled = enabled;
            runSearchBox.Enabled = enabled;
            // Opening the About box would take the game out of the front partway through a name.
            aboutButton.Enabled = enabled;
        }

        static string DescribeOutcome(TypingOutcome outcome, Game game, string searchText, bool runSearch)
        {
            switch (outcome)
            {
                case TypingOutcome.Done:
                    // Done with Run search on means the typist clicked Ent., unless the search
                    // text moved the game on by itself; either way the game is on the next
                    // screen, with no monster field to check, and pressing Ent. would hit that
                    // screen. Otherwise the game is waiting for Ent.
                    return runSearch || game.SearchTextMovesGameOn(searchText)
                        ? "Done. The game has moved on to the next screen."
                        : "Done. Check the monster field, then press " + game.EntKeyLabel + " in the game.";
                // Names the game, so an organizer who picked the wrong one can tell.
                case TypingOutcome.GameNotFound: return game.Name + " not found. Start it, then press Go again.";
                case TypingOutcome.CharacterWithoutKey: return "The search text has a character without a key.";
                case TypingOutcome.GameNotInFront: return "The game didn't come to the front. Click the game, then press Go again.";
                case TypingOutcome.GameClosed: return "The game window closed partway through, so typing stopped.";
                case TypingOutcome.GameLeftFront: return "The game lost the front partway through, so typing stopped.";
                default: return outcome.ToString();
            }
        }

        // A typed character that has a key, and would make a 13th, is stopped here so it does
        // nothing at all. Pastes don't come through KeyPress, so the cut and its note below
        // only happen for them. Characters without a key go on to be dropped and noted. A
        // stand-in counts as its symbol key, so it's stopped too.
        void SearchTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyboardLayout layout = SelectedGame.Layout;
            if (layout.HasKey(layout.SwapStandIn(e.KeyChar))
                && searchTextBox.TextLength - searchTextBox.SelectionLength >= MaxSearchTextLength)
            {
                e.Handled = true;
            }
        }

        // Runs on every edit, typed or pasted, so both are cleaned the same way.
        void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            KeyboardLayout layout = SelectedGame.Layout;

            // Stand-ins are swapped for their symbol keys first, so they're kept and counted
            // toward the 12 like any other key. The swap is one for one, so the caret stays put.
            string text = new string(searchTextBox.Text.Select(layout.SwapStandIn).ToArray());
            int caret = searchTextBox.SelectionStart;
            char[] dropped = text.Where(c => !layout.HasKey(c)).ToArray();

            // Drop characters without a key, moving the caret back by those before it so it
            // stays where the organizer was typing.
            string kept = new string(text.Where(layout.HasKey).ToArray());
            int keptCaret = caret - text.Take(caret).Count(c => !layout.HasKey(c));

            // The length limit applies after dropping, not through the box's MaxLength, which
            // would cut a paste before its characters without a key are dropped. The caret sits
            // at the end of what was just pasted, so cutting the excess just before it cuts the
            // tail off a long paste.
            int excess = kept.Length - MaxSearchTextLength;
            if (excess > 0)
            {
                keptCaret = Math.Max(0, keptCaret - excess);
                kept = kept.Remove(keptCaret, excess);
            }

            // Compared with the box's own text, not the swapped text, so a swap alone is written
            // back. Setting the text raises this event once more, with nothing to swap or drop,
            // which clears the note; so the note is set after.
            if (kept != searchTextBox.Text)
            {
                searchTextBox.Text = kept;
                searchTextBox.SelectionStart = keptCaret;
            }
            // The label has UseMnemonic off, so a dropped & shows as itself rather than as an
            // underline on the next character.
            var note = new List<string>();
            if (dropped.Length > 0)
            {
                note.Add("No key, dropped: " + string.Join(", ", dropped.Distinct().Select(c => c == ' ' ? "space" : c.ToString())));
            }

            if (excess > 0)
            {
                note.Add("Cut to " + MaxSearchTextLength);
            }

            droppedNoteLabel.Text = string.Join(". ", note);
        }

        void TypingRateBox_ValueChanged(object sender, EventArgs e)
        {
            // The box takes a typed fraction such as 2.5 as its value, while showing it rounded
            // to a whole number. Round the value too, so the rate used is the one shown. Setting
            // it raises this event once more, with the whole number.
            decimal whole = Math.Round(typingRateBox.Value, MidpointRounding.AwayFromZero);
            if (typingRateBox.Value != whole)
            {
                typingRateBox.Value = whole;
                return;
            }

            Settings.Default.TypingRate = (int)whole;
        }

        // Saved once on close, not on every change: each save rewrites user.config, and a quick
        // run of arrow clicks rewrote it so fast that anti-ransomware software took the tool for
        // ransomware and suspended it.
        void MainWindow_FormClosed(object sender, FormClosedEventArgs e)
        {
            // When the settings folder can't be written to, such as when anti-ransomware software
            // blocks the write, this throws, and WinForms' crash dialog would come up as the tool
            // closes. The typing rate and game just aren't kept instead.
            try
            {
                Settings.Default.Save();
            }
            catch (Exception)
            {
            }
        }

        // Identifies the hotkey in WM_HOTKEY. Any number works, since the window has only one.
        const int HotkeyId = 1;

        // The hotkey's combinations, tried in order; the first no other program has is kept.
        // Not Ctrl+Shift+M: other programs often take it, and most Ctrl+Shift+letters, by default.
        // The global-hotkey spec says why each of these was picked.
        static readonly (string Name, uint Modifiers, Keys Key)[] HotkeyCombinations =
        {
            ("Ctrl+Alt+Shift+M", MOD_CONTROL | MOD_ALT | MOD_SHIFT, Keys.M),
            ("Ctrl+Shift+F9", MOD_CONTROL | MOD_SHIFT, Keys.F9),
            ("Ctrl+Alt+Shift+F9", MOD_CONTROL | MOD_ALT | MOD_SHIFT, Keys.F9),
        };

        // Registered with the window's handle and released with it, so the combination reaches
        // other programs again once the tool closes. Tried once, at startup: one that another
        // program lets go of later isn't picked up. No auto-repeat, so holding the keys fires once.
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            string hotkeyName = null;
            foreach ((string Name, uint Modifiers, Keys Key) combination in HotkeyCombinations)
            {
                if (RegisterHotKey(Handle, HotkeyId, combination.Modifiers | MOD_NOREPEAT, (uint)combination.Key))
                {
                    hotkeyName = combination.Name;
                    break;
                }
            }

            hotkeyLabel.Text = "Hotkey: " + (hotkeyName ?? "none");

            // Said once, so the organizer isn't left pressing a combination that does nothing.
            // The first Go replaces it with its own status. The default needs nothing beyond the label.
            string defaultHotkey = HotkeyCombinations[0].Name;
            if (hotkeyName == null)
            {
                ShowStatus("All three hotkeys are taken by other programs, so there's no hotkey. Typing still works.", ErrorColor);
            }
            else if (hotkeyName != defaultHotkey)
            {
                ShowStatus(defaultHotkey + " is taken by another program, so the hotkey is " + hotkeyName + ".", ErrorColor);
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            UnregisterHotKey(Handle, HotkeyId);
            base.OnHandleDestroyed(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && m.WParam == (IntPtr)HotkeyId)
            {
                BringUpSearchText();
            }

            base.WndProc(ref m);
        }

        void BringUpSearchText()
        {
            // The search text box is disabled while Go types. Taking focus then would pull the
            // game out of the front partway through a name.
            if (!searchTextBox.Enabled)
            {
                return;
            }

            // A forgotten About box mustn't stop the next search text, so the hotkey closes it.
            // This window stays disabled until its ShowDialog returns, which is after this
            // message, so the rest is tried again from the queue. Should that still come before
            // the box has gone, it closes the box again and goes back on the queue.
            if (openAboutBox != null)
            {
                openAboutBox.Close();
                BeginInvoke((Action)BringUpSearchText);
                return;
            }

            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
            }

            // Windows normally stops a background program from taking the front, but the
            // program that receives a hotkey is allowed to: the key press was meant for it.
            Activate();
            searchTextBox.Focus();
            searchTextBox.SelectAll();
        }

        // ---- Win32 interop (user32.dll) ----

        const int WM_HOTKEY = 0x0312;
        const uint MOD_ALT = 0x0001;
        const uint MOD_CONTROL = 0x0002;
        const uint MOD_SHIFT = 0x0004;
        const uint MOD_NOREPEAT = 0x4000;

        [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr hwnd, int id, uint modifiers, uint key);
        [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr hwnd, int id);
    }
}
