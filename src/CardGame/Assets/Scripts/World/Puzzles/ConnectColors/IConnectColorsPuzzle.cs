using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Puzzles.ConnectColors
{
    public interface IConnectColorsPuzzle
    {
        void Configure(IReadOnlyList<ConnectColorsPuzzleConfig.Pair> orderedPairs, float touchTolerance);
    }
}
