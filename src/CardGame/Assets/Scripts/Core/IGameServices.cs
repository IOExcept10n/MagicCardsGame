using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public interface IGameServices : IServiceProvider
    {
        IGameDatabase GameDatabase { get; }
    }
}
