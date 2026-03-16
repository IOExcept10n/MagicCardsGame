using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public interface ITargetable
    {
        Transform Transform { get; }
        bool IsAlive { get; }
        public TargetLayers TargetLayers { get; }
    }

    [Serializable]
    [Flags]
    public enum TargetLayers
    {
        None,
        Player = 1 << 0,
        NPC = 1 << 1,
        PlayerSummon = 1 << 2,
        Enemy = 1 << 3,
        EnemySummon = 1 << 4,
        Neutral = 1 << 5,
    }
}
