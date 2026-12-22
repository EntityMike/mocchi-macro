// Game tests: what each game does with a search text, as far as the tool needs to know.

using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MocchiMacro.Tests
{
    [TestClass]
    public class GameTests
    {
        // In MR2 DX the 12th character moves the game on to the next screen, as Ent. does. In
        // MR1 DX it only moves the cursor onto END.
        [TestMethod]
        [DataRow("MR1 DX", "Mocchimocch", false)]
        [DataRow("MR1 DX", "Mocchimocchi", false)]
        [DataRow("MR2 DX", "Mocchimocch", false)]
        [DataRow("MR2 DX", "Mocchimocchi", true)]
        public void OnlyATwelveCharacterSearchTextInMr2DxMovesTheGameOnByItself(string gameName, string searchText, bool movesOn)
        {
            Game game = Game.All.Single(g => g.Name == gameName);

            Assert.AreEqual(movesOn, game.SearchTextMovesGameOn(searchText));
        }

        // In MR1 DX a click on END with the game's cursor elsewhere only moves the cursor onto it,
        // so it takes a second click, except after 12 characters, which leave the cursor on END.
        // In MR2 DX one click on Ent. runs the search, and after 12 characters there's none to click.
        [TestMethod]
        [DataRow("MR1 DX", "Mocchimocch", 2)]
        [DataRow("MR1 DX", "Mocchimocchi", 1)]
        [DataRow("MR2 DX", "Mocchimocch", 1)]
        [DataRow("MR2 DX", "Mocchimocchi", 0)]
        public void EntClicksToRunSearchFollowEachGamesCursorAndTwelfthCharacter(string gameName, string searchText, int clicks)
        {
            Game game = Game.All.Single(g => g.Name == gameName);

            Assert.AreEqual(clicks, game.EntClicksToRunSearch(searchText));
        }
    }
}
