// The Monster Rancher DX games the tool can type into: MR1 DX and MR2 DX. Each has the name
// shown in the main window's game dropdown, the title of its game window, its keyboard layout,
// what its Ent. key is labeled on screen, and whether a search text moves it on to the next
// screen by itself.

using System.Collections.Generic;

namespace MocchiMacro
{
    public class Game
    {
        public static readonly Game Mr1Dx = new Game("MR1 DX", "MF", KeyboardLayout.Mr1Dx, "END", twelfthCharacterMovesOn: false);
        public static readonly Game Mr2Dx = new Game("MR2 DX", "MF2", KeyboardLayout.Mr2Dx, "Ent.", twelfthCharacterMovesOn: true);

        // In the dropdown's order.
        public static readonly IReadOnlyList<Game> All = new[] { Mr1Dx, Mr2Dx };

        // The monster field holds at most 12 characters.
        const int MonsterFieldLength = 12;

        public string Name { get; }
        public string WindowTitle { get; }
        public KeyboardLayout Layout { get; }
        public string EntKeyLabel { get; }

        // Whether the 12th character moves the game on to the next screen, as Ent. does, or
        // only moves the game's cursor onto Ent., which still has to be pressed.
        readonly bool twelfthCharacterMovesOn;

        Game(string name, string windowTitle, KeyboardLayout layout, string entKeyLabel, bool twelfthCharacterMovesOn)
        {
            Name = name;
            WindowTitle = windowTitle;
            Layout = layout;
            EntKeyLabel = entKeyLabel;
            this.twelfthCharacterMovesOn = twelfthCharacterMovesOn;
        }

        // Whether typing this search text leaves the game on the next screen without Ent.
        // Then there's no monster field left to check, and a click at Ent.'s spot would land on
        // the next screen.
        public bool SearchTextMovesGameOn(string searchText) =>
            twelfthCharacterMovesOn && searchText.Length == MonsterFieldLength;

        // The dropdown shows each game by this.
        public override string ToString() => Name;
    }
}
