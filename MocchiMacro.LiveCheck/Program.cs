// The live check: runs the real tool against a fake game window and checks what its window really
// does, which the automated tests can't, since they use neither the window nor the mouse. For both
// games it checks where each click lands, ending with a run over every key on each keyboard. On
// MR2 DX it also types into the fake game window moved partway through, minimized before Go, and
// at two sizes other than the reference one, 1280x720 and 1440x900 (with black bars), which the
// typist must follow and scale to. All those runs keep Run search off. Then, with Run search on,
// it checks in each game that a short search text's clicks end on Ent., twice on END in MR1 DX,
// and that a 12-character one ends on END once in MR1 DX but clicks no Ent. in MR2 DX, whose
// 12th character moves the game on by itself. Along the way it checks the mascot's animations
// frame by frame, that every frame is drawn crisp, the status line after each kind of Go, the
// Run search checkbox's label in each game, the startup message when the hotkey is taken, that
// typing takes about as long as its clicks, and that the window stays responsive.
//
// It takes over the mouse for about two minutes, so it's run by hand, not with the tests:
//   dotnet build mocchi-macro.slnx
//   MocchiMacro.LiveCheck/bin/Debug/net48/MocchiMacro.LiveCheck.exe
// Watch the cursor land on each key, or look afterward at the pictures it saves in live-check-output
// next to the .exe: red rings are clicks, and the blue ring is where the layout puts Ent. (END in
// MR1 DX), which only the Run search runs click. It exits with 0 if everything passed.
//
// It can't show that the game accepts the clicks: the fake game window only records them, so
// whether the game takes an Ent. click so soon after the last key is for a check in the game.
// And the expected click positions come from the tool's own layouts, so the screenshot under the
// marks is what shows those layouts match the game. The fake game window puts its picture between
// black bars the way the game is thought to in fullscreen, so the 1440x900 run can't show the
// game does. It moves between two clicks, never during one's settle, when no typist could follow.
// And Go is pressed with the tool in front, as a click on it would leave it, so the minimized run
// doesn't show the hotkey restoring a game from behind another program.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace MocchiMacro.LiveCheck
{
    static class Program
    {
        // 12 characters, so typing ends the way a full name does, with keys from all over each keyboard.
        const string SearchText = "Mocchi+Tiger";

        // Short of 12 characters, so the game is still on the monster field when typing ends.
        const string ShortSearchText = "Mocchi";

        // The typist waits this long for the game to settle, and the last click takes this long.
        const int TypistStartMs = 500, LastClickMs = 100;
        const int BackspaceClicks = 12;

        // The most the search text box holds, so the most one Go can type.
        const int MaxSearchTextLength = 12;

        // How far measured times may be from the animation's, given timer ticks and captures.
        const int HoldToleranceMs = 300, TypingToleranceMs = 1000;

        // How far the fake game window moves partway through typing. Every key is left of x 1250 in
        // the 1600 px picture, so a typist that didn't follow would still click inside the window,
        // where the check sees it miss, rather than on whatever is beside it.
        const int MoveLeftPx = 100;

        // The animation's own times come from MascotAnimation, such as MascotAnimation.IdleLoopMs,
        // rather than copies here. So this checks the window plays them on time, not that they're
        // the chosen ones: MascotAnimationTests does that.

        public static readonly string OutputFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "live-check-output");

        static int failures;

        [STAThread]
        static int Main()
        {
            // Without this, Windows scales this program's numbers at display scaling above 100%, and
            // neither the 1600x900 window nor the clicks' positions would mean what they say. It has
            // to come before anything reads the screen.
            SetProcessDPIAware();

            // Go would click into a real game window, whichever one it found first.
            if (Game.All.Any(game => FindWindow(null, game.WindowTitle) != IntPtr.Zero))
            {
                Console.WriteLine("A game is running, so the check didn't start: Go would click into it.");
                return 2;
            }

            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            if (screen.Width < KeyboardLayout.ReferenceWidth || screen.Height < KeyboardLayout.ReferenceHeight + 50)
            {
                Console.WriteLine("The fake game window doesn't fit on the main screen, so clicks could miss it.");
                return 2;
            }

            Directory.CreateDirectory(OutputFolder);

            // Taken before the tool starts, so the tool shows its taken-hotkey startup message.
            bool holdingHotkey = RegisterHotKey(IntPtr.Zero, HotkeyId, MOD_ALT | MOD_CONTROL | MOD_SHIFT, (uint)Keys.M);

            using (var tool = ToolWindow.Launch())
            {
                Console.WriteLine("Display scaling: " + tool.Dpi * 100 / 96 + "%");
                tool.SaveScreenshot(Path.Combine(OutputFolder, "tool-window.png"));
                tool.SelectGame(Game.Mr2Dx);

                // Off for every run but the Run search ones, whatever this copy of the tool saved last.
                tool.SetRunSearch(false);
                var watcher = new MascotWatcher(tool);

                CheckIdleWithStartupMessage(tool, watcher);
                if (holdingHotkey)
                {
                    UnregisterHotKey(IntPtr.Zero, HotkeyId);
                }

                CheckRunSearchLabels(tool);
                CheckEmptyBox(tool, watcher);
                CheckGameNotFound(tool, watcher, Game.Mr2Dx);

                using (var fake = FakeGameWindow.Open(Game.Mr2Dx, tool))
                {
                    Console.WriteLine();
                    Console.WriteLine("Go on MR2 DX at 5 keys/s");
                    // Watched long enough for the hold to end and the emoticon to pop up once.
                    CheckGoRun(tool, watcher, fake, Game.Mr2Dx, typingRate: 5,
                        watchAfterMs: MascotAnimation.SuccessToIdleMs + MascotAnimation.IdleLoopMs, statusSays: "moved on");
                    fake.SaveMarkedPicture(Path.Combine(OutputFolder, "mr2-clicks.png"));

                    CheckMovedDuringTyping(tool, fake, Game.Mr2Dx);
                    CheckMinimizedBeforeGo(tool, fake, Game.Mr2Dx);
                }

                CheckOtherSize(tool, Game.Mr2Dx, new Size(1280, 720), "mr2-1280x720.png");
                CheckOtherSize(tool, Game.Mr2Dx, new Size(1440, 900), "mr2-1440x900.png");

                // Those runs don't watch the mascot, so its success is still playing. Go would cut
                // it short, which isn't checked, so the next run starts once it's over instead.
                watcher.Watch(MascotAnimation.SuccessToIdleMs);

                tool.SelectGame(Game.Mr1Dx);
                using (var fake = FakeGameWindow.Open(Game.Mr1Dx, tool))
                {
                    Console.WriteLine();
                    Console.WriteLine("Go on MR1 DX at 3 keys/s");
                    // The 12th character only moves MR1 DX's cursor onto END, which is left to the organizer.
                    CheckGoRun(tool, watcher, fake, Game.Mr1Dx, typingRate: 3, watchAfterMs: 1000, statusSays: "press END");
                    fake.SaveMarkedPicture(Path.Combine(OutputFolder, "mr1-clicks.png"));
                }

                CheckWholeKeyboard(tool, Game.Mr2Dx, "mr2-whole-keyboard.png");
                CheckWholeKeyboard(tool, Game.Mr1Dx, "mr1-whole-keyboard.png");

                // MR2 DX's 12th character moves the game on by itself, so Ent. would land on the
                // next screen. In MR1 DX a first click on END only moves the cursor onto it, so it
                // takes two, but the 12th character moves the cursor there, leaving one.
                CheckRunSearch(tool, Game.Mr2Dx, entClicksAfterShort: 1, entClicksAfterTwelve: 0, picturePrefix: "mr2-run-search");
                CheckRunSearch(tool, Game.Mr1Dx, entClicksAfterShort: 2, entClicksAfterTwelve: 1, picturePrefix: "mr1-run-search");

                Console.WriteLine();
                Check(watcher.UnknownFrames == 0, "Every frame matched its art exactly, so it's crisp (" + watcher.UnknownFrames + " didn't)");
                Check(watcher.SlowestReplyMs <= 200, "The window stayed responsive (slowest reply " + watcher.SlowestReplyMs + " ms)");
            }

            Console.WriteLine();
            Console.WriteLine(failures == 0 ? "All passed." : failures + " FAILED.");
            Console.WriteLine("Pictures: " + OutputFolder);
            return failures == 0 ? 0 : 1;
        }

        static void CheckIdleWithStartupMessage(ToolWindow tool, MascotWatcher watcher)
        {
            Console.WriteLine();
            Console.WriteLine("Idle, with a startup message showing");
            Check(tool.Status.Contains("taken"), "The startup message shows: " + tool.Status);

            // Long enough to see the face blink twice wherever in the loop the watch starts.
            List<(long Ms, string Frame)> timeline = watcher.Watch(2 * MascotAnimation.IdleLoopMs + 900);
            Show(timeline);
            Check(timeline.All(shown => shown.Frame.StartsWith("idle")), "Only idle frames, so no error");

            // Timed by idle-5, the blink, the one frame that shows once a loop. The first entry is
            // whatever showed when the watch started, not a change, so it's skipped.
            var blinks = timeline.Skip(1).Where(shown => shown.Frame == "idle-5").ToList();
            Check(blinks.Count >= 2 && Near(blinks[1].Ms - blinks[0].Ms, MascotAnimation.IdleLoopMs, HoldToleranceMs),
                "The face pops up and blinks about every 6 s");
        }

        // Ends with MR2 DX selected.
        static void CheckRunSearchLabels(ToolWindow tool)
        {
            Console.WriteLine();
            Console.WriteLine("The Run search checkbox's label");
            tool.SelectGame(Game.Mr1Dx);
            Check(tool.RunSearchLabel == "Press END after", "With MR1 DX: " + tool.RunSearchLabel);
            tool.SelectGame(Game.Mr2Dx);
            Check(tool.RunSearchLabel == "Press Ent. after", "With MR2 DX: " + tool.RunSearchLabel);
        }

        static void CheckEmptyBox(ToolWindow tool, MascotWatcher watcher)
        {
            Console.WriteLine();
            Console.WriteLine("Go with an empty box");
            tool.PressGo();
            CheckErrorPlayedOnce(watcher);
            Check(tool.Status.Contains("Type a search text"), "Status: " + tool.Status);
        }

        static void CheckGameNotFound(ToolWindow tool, MascotWatcher watcher, Game game)
        {
            Console.WriteLine();
            Console.WriteLine("Go with the game closed");
            tool.SetSearchText(SearchText);
            tool.PressGo();
            CheckErrorPlayedOnce(watcher);
            Check(tool.Status.Contains(game.Name + " not found"), "Status: " + tool.Status);
        }

        static void CheckErrorPlayedOnce(MascotWatcher watcher)
        {
            int watchMs = MascotAnimation.ErrorToIdleMs + 1000;
            List<(long Ms, string Frame)> timeline = watcher.Watch(watchMs);
            Show(timeline);
            CheckReaction(timeline, "error-1", mascot => mascot.PlayError(0), watchMs);
        }

        // statusSays is a part of the Done message, which says whether the game moved on.
        static void CheckGoRun(ToolWindow tool, MascotWatcher watcher, FakeGameWindow fake, Game game,
            int typingRate, int watchAfterMs, string statusSays)
        {
            tool.SetSearchText(SearchText);
            tool.SetTypingRate(typingRate);
            fake.ClearClicks();
            tool.PressGo();
            tool.WaitForGoDisabled();

            // Stops a set time after Go comes back, so success is watched as well as the typing.
            long goBackMs = -1;
            List<(long Ms, string Frame)> timeline = watcher.Watch(120000, elapsedMs =>
            {
                if (goBackMs < 0 && tool.GoEnabled)
                {
                    goBackMs = elapsedMs;
                }

                return goBackMs >= 0 && elapsedMs - goBackMs >= watchAfterMs;
            });

            // Success starts with the bubble rising, two frames before success-1. It's looked for
            // after typing starts, since a reaction from before this Go may show at the start.
            int typingAt = Math.Max(0, timeline.FindIndex(shown => shown.Frame.StartsWith("typing")));
            int riseAt = timeline.FindIndex(typingAt, shown => shown.Frame == "success-1") - 2;
            if (riseAt < typingAt)
            {
                Show(timeline);
                Check(false, "Plays success when typing ends. Status: " + tool.Status);
                return;
            }

            var typing = timeline.Skip(typingAt).Take(riseAt - typingAt).ToList();
            var after = timeline.Skip(riseAt).ToList();
            long typingEndMs = timeline[riseAt].Ms;
            Show(typing.Take(3).ToList(), "  ...");
            Show(after);

            long expectedTypingMs = TypistStartMs + (BackspaceClicks + SearchText.Length - 1) * 1000 / typingRate + LastClickMs;
            Check(Near(typingEndMs, expectedTypingMs, TypingToleranceMs),
                "Typing took about as long as its clicks (" + typingEndMs + " ms, expected about " + expectedTypingMs + ")");
            CheckTypingLoop(typing, typingEndMs);
            CheckReaction(after, "success-1", mascot => mascot.PlaySuccess(0), goBackMs + watchAfterMs);

            Check(tool.Status.StartsWith("Done") && tool.Status.Contains(statusSays), "Status: " + tool.Status);
            CheckClicks(fake.Clicks, ExpectedClicks(fake, game, SearchText));
        }

        // The move is made on a click, between two of the typist's, so every click is still due on
        // its key. At 3 keys/s, so a person can see the cursor follow.
        static void CheckMovedDuringTyping(ToolWindow tool, FakeGameWindow fake, Game game)
        {
            Console.WriteLine();
            Console.WriteLine("The fake game window moved " + MoveLeftPx + " px left partway through, on " + game.Name);
            CheckGoLands(tool, fake, game, typingRate: 3, beforeGo: () => fake.MoveLeftAfterClicks(BackspaceClicks + 3, MoveLeftPx));
        }

        // Go starts from the tool in front, as it does when a person clicks it or presses the
        // hotkey, since the typist needs the front to give the game.
        static void CheckMinimizedBeforeGo(ToolWindow tool, FakeGameWindow fake, Game game)
        {
            Console.WriteLine();
            Console.WriteLine("The fake game window minimized before Go, on " + game.Name);
            CheckGoLands(tool, fake, game, typingRate: 10, beforeGo: () =>
            {
                Check(fake.GiveFrontTo(tool.Handle), "The tool came to the front");
                fake.Minimize();
            });
        }

        static void CheckOtherSize(ToolWindow tool, Game game, Size clientSize, string pictureName)
        {
            Console.WriteLine();
            Console.WriteLine("Go on " + game.Name + " in a " + clientSize.Width + "x" + clientSize.Height + " window");
            tool.SelectGame(game);
            using (var fake = FakeGameWindow.Open(game, tool, clientSize))
            {
                CheckGoLands(tool, fake, game, typingRate: 10);
                fake.SaveMarkedPicture(Path.Combine(OutputFolder, pictureName));
            }
        }

        // A Go on the fake keyboard, checked by its status line and where its clicks land, with no
        // mascot watching.
        static void CheckGoLands(ToolWindow tool, FakeGameWindow fake, Game game, int typingRate, Action beforeGo = null)
        {
            Go(tool, fake, SearchText, typingRate, beforeGo);
            Check(tool.Status.StartsWith("Done"), "Status: " + tool.Status);
            CheckClicks(fake.Clicks, ExpectedClicks(fake, game, SearchText));
        }

        // Run search on, in a fake game window of its own: first a short search text, then a
        // 12-character one, each of whose clicks must end with Ent. (the blue ring) clicked as many
        // times as the game needs to run the search, which may be none. Either way the game has
        // moved on once Go is done, and the status line must say so. Run search is off again after.
        static void CheckRunSearch(ToolWindow tool, Game game, int entClicksAfterShort, int entClicksAfterTwelve, string picturePrefix)
        {
            tool.SelectGame(game);
            tool.SetRunSearch(true);
            using (var fake = FakeGameWindow.Open(game, tool))
            {
                CheckRunSearchGo(tool, fake, game, ShortSearchText, entClicksAfterShort);
                fake.SaveMarkedPicture(Path.Combine(OutputFolder, picturePrefix + "-short.png"));
                CheckRunSearchGo(tool, fake, game, SearchText, entClicksAfterTwelve);
                fake.SaveMarkedPicture(Path.Combine(OutputFolder, picturePrefix + "-12.png"));
            }

            tool.SetRunSearch(false);
        }

        // At 5 keys/s, so a person can see whether the last clicks land on Ent.
        static void CheckRunSearchGo(ToolWindow tool, FakeGameWindow fake, Game game, string searchText, int entClicks)
        {
            Console.WriteLine();
            Console.WriteLine("Run search on " + game.Name + " with " + searchText.Length + " characters, then "
                + entClicks + " click" + (entClicks == 1 ? "" : "s") + " on " + game.EntKeyLabel);
            Go(tool, fake, searchText, typingRate: 5);
            Check(tool.Status.StartsWith("Done") && tool.Status.Contains("moved on"), "Status: " + tool.Status);

            IEnumerable<PointF> expected = ExpectedClicks(fake, game, searchText)
                .Concat(Enumerable.Repeat(fake.ToPicture(game.Layout.Enter), entClicks));
            CheckClicks(fake.Clicks, expected);
        }

        // One Go on the fake keyboard, waited out. beforeGo runs once the clicks are cleared, just
        // before Go is pressed.
        static void Go(ToolWindow tool, FakeGameWindow fake, string searchText, int typingRate, Action beforeGo = null)
        {
            tool.SetSearchText(searchText);
            tool.SetTypingRate(typingRate);
            fake.ClearClicks();
            beforeGo?.Invoke();
            tool.PressGo();
            tool.WaitForGoDisabled();
            tool.WaitForGoEnabled();
        }

        // Every key a search text can use, over as many Go runs as the box's limit takes. The marks
        // build up over the runs, so the saved picture shows every key clicked. Run search is off,
        // so that's every key but Ent., which the Run search runs click; the picture's blue ring
        // shows where it is.
        static void CheckWholeKeyboard(ToolWindow tool, Game game, string pictureName)
        {
            const int typingRate = 10;

            // The layouts can say whether a character has a key but can't list them, so every
            // character is asked. In character order, which scatters the clicks across the keyboard.
            var keys = Enumerable.Range(char.MinValue, char.MaxValue + 1)
                .Select(code => (char)code).Where(game.Layout.HasKey).ToList();
            var searchTexts = Enumerable.Range(0, (keys.Count + MaxSearchTextLength - 1) / MaxSearchTextLength)
                .Select(run => new string(keys.Skip(run * MaxSearchTextLength).Take(MaxSearchTextLength).ToArray())).ToList();

            Console.WriteLine();
            Console.WriteLine("Every key on " + game.Name + " at " + typingRate + " keys/s: "
                + keys.Count + " keys over " + searchTexts.Count + " Go runs");

            tool.SelectGame(game);
            tool.SetTypingRate(typingRate);
            using (var fake = FakeGameWindow.Open(game, tool))
            {
                var expected = new List<PointF>();
                int doneRuns = 0;
                foreach (string searchText in searchTexts)
                {
                    tool.SetSearchText(searchText);
                    tool.PressGo();
                    tool.WaitForGoDisabled();
                    tool.WaitForGoEnabled();
                    if (tool.Status.StartsWith("Done"))
                    {
                        doneRuns++;
                    }

                    expected.AddRange(ExpectedClicks(fake, game, searchText));
                }

                Check(doneRuns == searchTexts.Count, "Every Go run ended in Done (" + doneRuns + " of " + searchTexts.Count + ")");
                CheckClicks(fake.Clicks, expected);
                fake.SaveMarkedPicture(Path.Combine(OutputFolder, pictureName));
            }
        }

        static void CheckTypingLoop(List<(long Ms, string Frame)> typing, long typingEndMs)
        {
            string[] loopFrames = { "typing-1", "typing-2", "typing-3", "typing-4" };

            // At the very start, an idle frame can show for one tick before the loop takes over.
            Check(typing.Where(shown => shown.Ms > 100).All(shown => loopFrames.Contains(shown.Frame)),
                "Only the typing loop's frames while typing");

            int loops = typing.Count(shown => shown.Frame == "typing-1");
            Check(loops >= typingEndMs / MascotAnimation.TypingLoopMs - 2, "The loop ran the whole time (" + loops + " loops)");

            long longestGapMs = typing.Zip(typing.Skip(1), (a, b) => b.Ms - a.Ms).DefaultIfEmpty().Max();
            longestGapMs = Math.Max(longestGapMs, typingEndMs - typing.Last().Ms);
            Check(longestGapMs <= MascotAnimation.LongestTypingFrameMs + HoldToleranceMs, "The loop never stalled (longest frame " + longestGapMs + " ms)");
        }

        // Checks a reaction against MascotAnimation itself: the bubble rises (idle-2, idle-3) just
        // before firstFrame, and from firstFrame on the window shows the same frames in the same
        // order, at about the same times, as a fresh MascotAnimation plays them, on into idle.
        // Every change due before the watch stopped at watchEndMs must have been seen.
        static void CheckReaction(List<(long Ms, string Frame)> timeline, string firstFrame,
            Action<MascotAnimation> play, long watchEndMs)
        {
            string name = firstFrame.Split('-')[0];
            int at = timeline.FindIndex(shown => shown.Frame == firstFrame);
            if (at < 2)
            {
                Check(false, "Plays " + name);
                return;
            }

            Check(FramesOf(timeline.Skip(at - 2).Take(2).ToList()) == "idle-2 idle-3", "The bubble rises before " + name);

            long seenForMs = watchEndMs - timeline[at].Ms;
            var seen = timeline.Skip(at).Select(shown => (Ms: shown.Ms - timeline[at].Ms, shown.Frame)).ToList();
            var expected = ExpectedFrom(play, firstFrame, seenForMs + 1000);
            int due = expected.Count(change => change.Ms <= seenForMs - HoldToleranceMs);

            bool sameFrames = seen.Count >= due && seen.Count <= expected.Count
                && seen.Select(shown => shown.Frame).SequenceEqual(expected.Take(seen.Count).Select(change => change.Frame));
            Check(sameFrames, "Plays " + name + " frame by frame, then idles (" + seen.Count + " changes, " + due + " due)");
            if (sameFrames)
            {
                long worstMs = seen.Zip(expected, (shown, change) => Math.Abs(shown.Ms - change.Ms)).Max();
                Check(worstMs <= HoldToleranceMs, "Each frame came on time (off by at most " + worstMs + " ms)");
            }
        }

        // The frame changes a fresh MascotAnimation plays after play, from firstFrame's first
        // showing on, in ms from that showing, for forMs. A minute at most, so a frame name that
        // never plays gives an empty list rather than a hang.
        static List<(long Ms, string Frame)> ExpectedFrom(Action<MascotAnimation> play, string firstFrame, long forMs)
        {
            var mascot = new MascotAnimation();
            play(mascot);

            var changes = new List<(long Ms, string Frame)>();
            long startMs = -1;
            for (long ms = 0; ms < 60000 && (startMs < 0 || ms - startMs < forMs); ms++)
            {
                string frame = mascot.FrameAt(ms);
                if (startMs < 0 && frame == firstFrame)
                {
                    startMs = ms;
                }

                if (startMs >= 0 && (changes.Count == 0 || changes.Last().Frame != frame))
                {
                    changes.Add((ms - startMs, frame));
                }
            }
            return changes;
        }

        // In the fake game window's own coordinates, which a move doesn't change.
        static IEnumerable<PointF> ExpectedClicks(FakeGameWindow fake, Game game, string searchText) =>
            Enumerable.Repeat(game.Layout.Backspace, BackspaceClicks).Concat(searchText.Select(game.Layout.KeyCenter))
                .Select(fake.ToPicture);

        static void CheckClicks(IReadOnlyList<Point> clicks, IEnumerable<PointF> expectedClicks)
        {
            var expected = expectedClicks.ToList();
            Check(clicks.Count == expected.Count, "Clicked every key (" + clicks.Count + " of " + expected.Count + ")");

            // Each click lands on the key's measured center scaled into the fake game window's
            // picture, less the fraction the typist cuts off.
            int misses = clicks.Zip(expected, (click, key) => Math.Abs(click.X - key.X) <= 1 && Math.Abs(click.Y - key.Y) <= 1)
                .Count(onKey => !onKey);
            Check(misses == 0, "Every click landed on its key (" + misses + " missed)");
        }

        static string FramesOf(List<(long Ms, string Frame)> timeline) => string.Join(" ", timeline.Select(shown => shown.Frame));

        static bool Near(long actual, long expected, int tolerance) => Math.Abs(actual - expected) <= tolerance;

        static void Show(List<(long Ms, string Frame)> timeline, string suffix = "")
        {
            Console.WriteLine("  " + string.Join(", ", timeline.Select(shown => shown.Frame + " at " + shown.Ms)) + suffix);
        }

        static void Check(bool passed, string what)
        {
            Console.WriteLine((passed ? "  pass  " : "  FAIL  ") + what);
            if (!passed)
            {
                failures++;
            }
        }

        // ---- Win32 interop (user32.dll) ----

        // Any number works, since the hotkey is only held for this program's first check.
        const int HotkeyId = 1;
        const uint MOD_ALT = 0x0001, MOD_CONTROL = 0x0002, MOD_SHIFT = 0x0004;

        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string className, string title);
        [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr hwnd, int id, uint modifiers, uint key);
        [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr hwnd, int id);
    }
}
