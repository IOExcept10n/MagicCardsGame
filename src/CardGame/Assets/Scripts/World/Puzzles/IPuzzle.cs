using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Puzzles
{
    public interface IPuzzle
    {
        event Action OnSucceeded;
        event Action OnFailed;
        void Begin();
        void Cancel();
    }
}
