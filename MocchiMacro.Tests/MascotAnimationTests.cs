// Mascot animation tests: which frame shows at which moment, with no window or real clock
// involved. The expected frames and times are the ones ticket 01 of the new-art spec settled
// on, written out here rather than read from MascotAnimation.

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MocchiMacro.Tests
{
    [TestClass]
    public class MascotAnimationTests
    {
        [TestMethod]
        public void IdleWaitsThenTheFacePopsUpBlinksAndSinksBack()
        {
            var mascot = new MascotAnimation();

            long endMs = AssertPlays(mascot.FrameAt, 0,
                ("idle-1", 4000), ("idle-2", 120), ("idle-3", 120),
                ("idle-4", 700), ("idle-5", 120), ("idle-4", 680),
                ("idle-3", 120), ("idle-2", 120));

            // A loop is 5980 ms, and the face pops up again 4 s into the next one.
            Assert.AreEqual(5980, endMs);
            Assert.AreEqual("idle-1", mascot.FrameAt(5980));
            Assert.AreEqual("idle-1", mascot.FrameAt(9979));
            Assert.AreEqual("idle-2", mascot.FrameAt(9980));
        }

        // Typing: 1 170, 2 170, 3 170, 4 170, looping. 680 ms a loop.
        [TestMethod]
        public void TypingLoopsAtItsOwnSpeedForAsLongAsItRuns()
        {
            var mascot = new MascotAnimation();
            mascot.PlayTyping(1000);

            Assert.AreEqual("typing-1", mascot.FrameAt(1000));
            Assert.AreEqual("typing-1", mascot.FrameAt(1169));
            Assert.AreEqual("typing-2", mascot.FrameAt(1170));
            Assert.AreEqual("typing-3", mascot.FrameAt(1340));
            Assert.AreEqual("typing-4", mascot.FrameAt(1510));
            Assert.AreEqual("typing-4", mascot.FrameAt(1679));

            // It comes round again, and is still going 35 loops later. That's about 24 s, what a
            // 12-character search text at 1 key/s takes with its 12 BS clicks.
            Assert.AreEqual("typing-1", mascot.FrameAt(1680));
            Assert.AreEqual("typing-3", mascot.FrameAt(1000 + 35 * 680 + 340));
        }

        [TestMethod]
        public void SuccessRisesTwinklesAndPumpsThenSinksIntoIdle()
        {
            var mascot = new MascotAnimation();
            mascot.PlayTyping(0);
            mascot.PlaySuccess(1000);

            long endMs = AssertPlays(mascot.FrameAt, 1000,
                ("idle-2", 120), ("idle-3", 120),
                ("success-1", 300), ("success-2", 300),
                ("success-3", 300), ("success-4", 300), ("success-3", 300), ("success-4", 300),
                ("success-3", 300), ("success-4", 300), ("success-3", 300), ("success-4", 300),
                ("idle-4", 300), ("idle-3", 120), ("idle-2", 120));

            // Idle starts from its beginning, so the face is a full 4 s away.
            Assert.AreEqual(4780, endMs);
            Assert.AreEqual("idle-1", mascot.FrameAt(4780));
            Assert.AreEqual("idle-1", mascot.FrameAt(8779));
            Assert.AreEqual("idle-2", mascot.FrameAt(8780));
        }

        [TestMethod]
        public void ErrorRisesThrobsAndJabsThenSinksIntoIdle()
        {
            var mascot = new MascotAnimation();
            mascot.PlayError(1000);

            long endMs = AssertPlays(mascot.FrameAt, 1000,
                ("idle-2", 120), ("idle-3", 120),
                ("error-1", 300), ("error-2", 300),
                ("error-3", 400), ("error-4", 200), ("error-3", 400), ("error-4", 200),
                ("error-3", 400), ("error-4", 200), ("error-3", 400), ("error-4", 200),
                ("idle-4", 300), ("idle-3", 120), ("idle-2", 120));

            Assert.AreEqual(4780, endMs);
            Assert.AreEqual("idle-1", mascot.FrameAt(4780));
        }

        [TestMethod]
        public void TypingCutsAReactionShort()
        {
            var mascot = new MascotAnimation();
            mascot.PlaySuccess(1000);
            Assert.AreEqual("success-3", mascot.FrameAt(2000));

            mascot.PlayTyping(2000);

            Assert.AreEqual("typing-1", mascot.FrameAt(2000));
            Assert.AreEqual("typing-2", mascot.FrameAt(2170));
        }

        // Go with an empty box during a reaction ends in an error. The bubble rises again even
        // though it's already up: the ticket chose that dip over code to avoid it.
        [TestMethod]
        public void ErrorCutsASuccessShortAndTheBubbleRisesAgain()
        {
            var mascot = new MascotAnimation();
            mascot.PlaySuccess(1000);
            mascot.PlayError(2000);

            Assert.AreEqual("idle-2", mascot.FrameAt(2000));
            Assert.AreEqual("idle-3", mascot.FrameAt(2120));
            Assert.AreEqual("error-1", mascot.FrameAt(2240));
            Assert.AreEqual("idle-2", mascot.FrameAt(5779));
            Assert.AreEqual("idle-1", mascot.FrameAt(5780));
        }

        // The About box's picture, timed from when the box shows: a deadpan stare, the speech
        // bubble's tail drawn out, the bubble waiting empty, then "OK", which stays.
        [TestMethod]
        public void AboutBoxArtStaresThenSaysOkAndHoldsIt()
        {
            long endMs = AssertPlays(MascotAnimation.AboutFrameAt, 0,
                ("about-1", 1500), ("about-2", 120), ("about-3", 120),
                ("about-4", 120), ("about-5", 500));

            Assert.AreEqual(2360, endMs);
            Assert.AreEqual("about-6", MascotAnimation.AboutFrameAt(2360));
            Assert.AreEqual("about-6", MascotAnimation.AboutFrameAt(10 * 60 * 1000));
        }

        // The live check and the animation viewer read these rather than keeping their own copies,
        // so a wrong one would quietly loosen the check or cut the viewer's loop short. Each is
        // checked against what plays: the frame just before it and at it.
        [TestMethod]
        public void TheTimingsOtherProgramsReadMatchWhatPlays()
        {
            var idle = new MascotAnimation();
            Assert.AreEqual("idle-2", idle.FrameAt(MascotAnimation.IdleLoopMs - 1));
            Assert.AreEqual("idle-1", idle.FrameAt(MascotAnimation.IdleLoopMs));

            var typing = new MascotAnimation();
            typing.PlayTyping(0);
            Assert.AreEqual("typing-4", typing.FrameAt(MascotAnimation.TypingLoopMs - 1));
            Assert.AreEqual("typing-1", typing.FrameAt(MascotAnimation.TypingLoopMs));

            // Measured by watching how long each frame stays over one loop.
            int longestMs = 0, runMs = 0;
            for (long ms = 0; ms < MascotAnimation.TypingLoopMs; ms++)
            {
                runMs = ms > 0 && typing.FrameAt(ms) == typing.FrameAt(ms - 1) ? runMs + 1 : 1;
                longestMs = System.Math.Max(longestMs, runMs);
            }
            Assert.AreEqual(longestMs, MascotAnimation.LongestTypingFrameMs);

            // The last frame before idle is the sink's idle-2, then idle starts at idle-1.
            var success = new MascotAnimation();
            success.PlaySuccess(0);
            Assert.AreEqual("idle-2", success.FrameAt(MascotAnimation.SuccessToIdleMs - 1));
            Assert.AreEqual("idle-1", success.FrameAt(MascotAnimation.SuccessToIdleMs));

            var error = new MascotAnimation();
            error.PlayError(0);
            Assert.AreEqual("idle-2", error.FrameAt(MascotAnimation.ErrorToIdleMs - 1));
            Assert.AreEqual("idle-1", error.FrameAt(MascotAnimation.ErrorToIdleMs));

            Assert.AreEqual("about-5", MascotAnimation.AboutFrameAt(MascotAnimation.AboutToOkMs - 1));
            Assert.AreEqual("about-6", MascotAnimation.AboutFrameAt(MascotAnimation.AboutToOkMs));
        }

        // Checks that each step's frame shows from its first millisecond to its last, one step
        // after another from startMs, and returns when the last step ends.
        static long AssertPlays(Func<long, string> frameAt, long startMs, params (string Frame, int Ms)[] steps)
        {
            long stepStartMs = startMs;
            foreach ((string Frame, int Ms) step in steps)
            {
                long lastMs = stepStartMs + step.Ms - 1;
                Assert.AreEqual(step.Frame, frameAt(stepStartMs), "At " + stepStartMs + " ms");
                Assert.AreEqual(step.Frame, frameAt(lastMs), "At " + lastMs + " ms");
                stepStartMs += step.Ms;
            }
            return stepStartMs;
        }
    }
}
