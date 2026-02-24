using System;
using System.Collections.Generic;
using System.Text;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health
{
    interface IReadOnlyHealth
    {
        float Current { get; }
        float Max { get; }
        float Normalized { get; }
        bool IsAlive { get; }
    }
}
