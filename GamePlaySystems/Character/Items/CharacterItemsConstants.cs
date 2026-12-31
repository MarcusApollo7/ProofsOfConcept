using System.Collections.Generic;

namespace TheUnbornQueen.GamePlaySystems.Character.Items;
internal class CharacterItemsConstants
    {
    public static Dictionary<string, float> BasicSwordStats => new() { { CharacterConstants.Str, 1.75f }, { CharacterConstants.Dex, 1.75f } };
    }
