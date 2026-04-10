using System;
using System.Collections.Generic;
using System.Text;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public interface IGameDatabase
    {
        IDefinitionDatabase<T> GetDatabase<T>() where T : IDefinition;

        bool TryGetDatabase<T>(out IDefinitionDatabase<T> database) where T : IDefinition;
    }
}
