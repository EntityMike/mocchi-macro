// Types a search text into the game's monster field by clicking keys on its keyboard, using
// the keyboard layout of the game it was given: it brings the game to the front (restoring it
// if minimized), clicks BS enough times to clear the field, then each key of the search text.
// With Run search on, it then clicks Ent. as many times as the game it was given says it takes
// to run the search: twice where a first click only moves the game's cursor onto Ent., and not
// at all once the search text has moved the game on to the next screen by itself, where a click
// at Ent.'s spot would land on that screen. With Run search off, it stops before Ent., so the
// organizer can check the text and run the search themselves. A search text with a character
// the keyboard has no key for is refused before any click. It stops if the game closes or
// another window takes the front partway through. It reports how typing went, and clicks
// nothing more once something has gone wrong.

using System.Drawing;
using System.Linq;

namespace MocchiMacro
{
    public enum TypingOutcome
    {
        Done,
        GameNotFound,
        CharacterWithoutKey,
        GameNotInFront,
        GameClosed,
        GameLeftFront,
    }

    public class Typist
    {
        // The monster field holds at most 12 characters, so 12 BS always clears it.
        const int ClearCount = 12;

        // How long to wait for the game to come to the front, checking every so often.
        const int InFrontTimeoutMs = 5000;
        const int InFrontCheckMs = 50;

        // Once in front, the game needs a moment before it takes clicks.
        const int ReadyAfterInFrontMs = 500;

        readonly IGamePort port;
        readonly Game game;

        public Typist(IGamePort port, Game game)
        {
            this.port = port;
            this.game = game;
        }

        // With runSearch, Ent. is clicked after the last key as many times as the game says the
        // search text needs.
        public TypingOutcome Type(string searchText, int typingRate, bool runSearch)
        {
            KeyboardLayout layout = game.Layout;

            // Checked before any click, BS included, so text the keyboard can't type leaves the
            // monster field as it was. The search text box already drops such characters; this
            // guards text that reaches the typist another way.
            if (!searchText.All(layout.HasKey))
            {
                return TypingOutcome.CharacterWithoutKey;
            }

            if (!port.FindGame())
            {
                return TypingOutcome.GameNotFound;
            }

            // Restore only a minimized game: restoring a maximized one would shrink it.
            if (port.IsMinimized())
            {
                port.Restore();
            }

            // Clicks land on whatever window is in front at the key's spot, so the game must
            // really be in front before the first one.
            port.BringToFront();
            long askedMs = port.NowMs;
            while (!port.IsInFront())
            {
                if (!port.GameStillExists())
                {
                    return TypingOutcome.GameClosed;
                }

                if (port.NowMs - askedMs >= InFrontTimeoutMs)
                {
                    return TypingOutcome.GameNotInFront;
                }

                port.Wait(InFrontCheckMs);
            }
            port.Wait(ReadyAfterInFrontMs);

            // Each Ent. click is one more key on the same schedule, with the same check before it,
            // so none is reached once typing has stopped partway.
            PointF[] keys = Enumerable.Repeat(layout.Backspace, ClearCount)
                .Concat(searchText.Select(layout.KeyCenter))
                .Concat(Enumerable.Repeat(layout.Enter, runSearch ? game.EntClicksToRunSearch(searchText) : 0))
                .ToArray();

            // Schedule each click against the clock (click n at n intervals from the start)
            // instead of waiting a fixed gap, so late wake-ups don't add up.
            double intervalMs = 1000.0 / typingRate;
            long startMs = port.NowMs;
            for (int n = 0; n < keys.Length; n++)
            {
                long waitMs = startMs + (long)(n * intervalMs) - port.NowMs;
                if (waitMs > 0)
                {
                    port.Wait((int)waitMs);
                }

                TypingOutcome? stop = ReasonToStop();
                if (stop.HasValue)
                {
                    return stop.Value;
                }

                // Read the client area before every click, so typing follows the window if it moves.
                Rectangle picture = FindPicture(port.ReadClientArea());
                port.Click(ToScreen(keys[n], picture));
            }

            // Checked once more after the last click: the port skips a press when the game has
            // gone during the click, so the last key may not have reached it.
            return ReasonToStop() ?? TypingOutcome.Done;
        }

        // Why the next click mustn't happen, or null if it can. Once the game is gone, or another
        // window has taken the front (such as after Alt+Tab), a click would land on whatever window
        // is at the key's spot. A minimized game's clicks would land at the edge of the screen.
        TypingOutcome? ReasonToStop()
        {
            if (!port.GameStillExists())
            {
                return TypingOutcome.GameClosed;
            }

            if (!port.IsInFront())
            {
                return TypingOutcome.GameLeftFront;
            }

            return null;
        }

        // The game's 16:9 picture inside the client area. In a window it fills the client area;
        // in fullscreen on a monitor that isn't 16:9 it sits centered between black bars, at the
        // sides of a wider monitor or above and below a taller one. Bars are cut off to whole
        // pixels, so a window a fraction of a pixel off 16:9 (854x480) gets none.
        static Rectangle FindPicture(Rectangle client)
        {
            // How far the client area is off 16:9, kept in whole numbers: width - height * 16/9
            // times 9, which is also height - width * 9/16 times -16.
            int offBy = client.Width * 9 - client.Height * 16;
            if (offBy > 0)
            {
                int bar = offBy / 18;
                return new Rectangle(client.Left + bar, client.Top, client.Width - 2 * bar, client.Height);
            }
            else
            {
                int bar = -offBy / 32;
                return new Rectangle(client.Left, client.Top + bar, client.Width, client.Height - 2 * bar);
            }
        }

        // Scales a key's center from the reference picture to the actual picture, cutting
        // fractions off to whole pixels as the keyboard test did.
        static Point ToScreen(PointF key, Rectangle picture)
        {
            return new Point(
                picture.Left + (int)((double)key.X * picture.Width / KeyboardLayout.ReferenceWidth),
                picture.Top + (int)((double)key.Y * picture.Height / KeyboardLayout.ReferenceHeight));
        }
    }
}
