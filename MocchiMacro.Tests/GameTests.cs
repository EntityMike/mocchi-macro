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
    }
}
