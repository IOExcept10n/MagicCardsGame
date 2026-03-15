using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat
{
    /// <summary>
    /// Represents a global combat context for the game. It contains shared combat-related info for client synchronization.
    /// </summary>
    public class CombatContext
    {
        public CombatContext(DeterministicRng rng, IUnitRegistry unitRegistry)
        {
            Rng = rng;
            UnitRegistry = unitRegistry;
        }

        public DeterministicRng Rng { get; }
        public float CurrentTime => Time.time;
        public float DeltaTime => Time.deltaTime;
        public IUnitRegistry UnitRegistry { get; }
    }
}
