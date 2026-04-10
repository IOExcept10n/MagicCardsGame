using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters
{
    /// <summary>
    /// Represents a global characters context for the game. It contains shared character-related info for client synchronization.
    /// </summary>
    public class CharacterContext
    {
        public CharacterContext(DeterministicRng rng, IUnitRegistry unitRegistry, IGameDatabase gameDatabase)
        {
            Rng = rng;
            UnitRegistry = unitRegistry;
            GameDatabase = gameDatabase;
        }

        public DeterministicRng Rng { get; }
        public float CurrentTime => Time.time;
        public float DeltaTime => Time.deltaTime;
        public IUnitRegistry UnitRegistry { get; }
        public IGameDatabase GameDatabase { get; }
    }
}
