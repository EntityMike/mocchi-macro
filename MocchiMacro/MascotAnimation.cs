// Decides which mascot frame shows at any moment. It knows nothing of windows or clocks: the
// window passes in the time and draws the frame named back. Working from the time rather than
// stepping frame by frame means a late timer tick can't slow the animation down.
// Idle and typing loop. Success and error play once, then idle resumes from its beginning by
// itself. A new Play cuts short whatever is showing. It also times the About box's picture,
// so every animation's timings are in one place.

using System.Linq;

namespace MocchiMacro
{
    public class MascotAnimation
    {
        // Each animation's frames, named like their PNGs in art/png, and how long each shows. This
        // is the only place the timings live; they're the repo owner's, tuned by eye.

        // The hands wait, then the emoticon pops up between them, blinks once, and sinks back.
        static readonly Animation Idle = new Animation(loops: true,
            ("idle-1", 4000), ("idle-2", 120), ("idle-3", 120),
            ("idle-4", 700), ("idle-5", 120), ("idle-4", 680),
            ("idle-3", 120), ("idle-2", 120));

        // A straight loop at about 6 frames a second, as the pixel-art editor previews it.
        static readonly Animation Typing = new Animation(loops: true,
            ("typing-1", 170), ("typing-2", 170), ("typing-3", 170), ("typing-4", 170));

        // Success and error are written out whole, as they play. The bubble rises the way idle's
        // does, the reaction plays, its last two frames alternate for 2.4 s so the hold keeps
        // moving, and the bubble sinks the way idle's does. It rises even when it's already up,
        // after an empty-box Go mid-reaction; that dip is rare and brief, so it isn't avoided.
        static readonly Animation Success = new Animation(loops: false,
            ("idle-2", 120), ("idle-3", 120),
            ("success-1", 300), ("success-2", 300),
            ("success-3", 300), ("success-4", 300), ("success-3", 300), ("success-4", 300),
            ("success-3", 300), ("success-4", 300), ("success-3", 300), ("success-4", 300),
            ("idle-4", 300), ("idle-3", 120), ("idle-2", 120));

        // The anger mark throbs: a short beat on error-4, then back to error-3.
        static readonly Animation Error = new Animation(loops: false,
            ("idle-2", 120), ("idle-3", 120),
            ("error-1", 300), ("error-2", 300),
            ("error-3", 400), ("error-4", 200), ("error-3", 400), ("error-4", 200),
            ("error-3", 400), ("error-4", 200), ("error-3", 400), ("error-4", 200),
            ("idle-4", 300), ("idle-3", 120), ("idle-2", 120));

        // The About box's picture, from when the box shows: a deadpan stare, the speech bubble's
        // tail drawn out, a beat with the bubble empty, then "OK", which stays while it's open.
        // about-6's 1 ms only makes it the last step; past the end, the last step stays.
        static readonly Animation About = new Animation(loops: false,
            ("about-1", 1500), ("about-2", 120), ("about-3", 120), ("about-4", 120), ("about-5", 500),
            ("about-6", 1));

        // The About box has no reactions to play, so it only needs the frame for the time since
        // it showed.
        public static string AboutFrameAt(long elapsedMs) => About.FrameAfter(elapsedMs);

        // The times the live check and the animation viewer read, worked out from the tables above
        // so they're never a second copy to keep in step. The tables themselves are checked by
        // MascotAnimationTests.
        public static int IdleLoopMs => Idle.LengthMs;
        public static int TypingLoopMs => Typing.LengthMs;
        public static int LongestTypingFrameMs => Typing.LongestStepMs;
        // From Play until idle resumes.
        public static int SuccessToIdleMs => Success.LengthMs;
        public static int ErrorToIdleMs => Error.LengthMs;
        // From when the About box shows until "OK" is up: all but about-6's 1 ms.
        public static int AboutToOkMs => About.LengthMs - 1;

        Animation playing = Idle;
        long startedMs;

        public void PlayTyping(long nowMs) => Play(Typing, nowMs);
        public void PlaySuccess(long nowMs) => Play(Success, nowMs);
        public void PlayError(long nowMs) => Play(Error, nowMs);

        void Play(Animation animation, long nowMs)
        {
            playing = animation;
            startedMs = nowMs;
        }

        public string FrameAt(long nowMs)
        {
            long elapsedMs = nowMs - startedMs;
            return playing.Loops || elapsedMs < playing.LengthMs
                ? playing.FrameAfter(elapsedMs)
                : Idle.FrameAfter(elapsedMs - playing.LengthMs);
        }

        class Animation
        {
            readonly (string Frame, int Ms)[] steps;

            public Animation(bool loops, params (string Frame, int Ms)[] steps)
            {
                Loops = loops;
                this.steps = steps;
                LengthMs = steps.Sum(step => step.Ms);
                LongestStepMs = steps.Max(step => step.Ms);
            }

            public bool Loops { get; }
            public int LengthMs { get; }
            public int LongestStepMs { get; }

            // Past the end, a loop comes round again and anything else stays on its last frame,
            // as the About box's picture does. Success and error never get there: idle takes over.
            public string FrameAfter(long elapsedMs)
            {
                if (Loops)
                {
                    elapsedMs %= LengthMs;
                }

                foreach ((string Frame, int Ms) step in steps)
                {
                    if (elapsedMs < step.Ms)
                    {
                        return step.Frame;
                    }

                    elapsedMs -= step.Ms;
                }
                return steps.Last().Frame;
            }
        }
    }
}
