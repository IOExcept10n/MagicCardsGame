using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat
{
    /// <summary>
    /// Represents a global combat context for the game. It contains shared combat-related info for client synchronization.
    /// </summary>
    public class CombatContext
    {
        public DeterministicRng Rng { get; } = new(); // HACK: replace the initialization
        public float CurrentTime => Time.time;
    }
}
