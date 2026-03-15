using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat
{
    public interface IUnitRegistry
    {
        IReadOnlyList<ITargetable> WorldTargetsRegistry { get; }
        IReadOnlyList<Character> WorldCharacterRegistry { get; }

        IEnumerable<ITargetable> GetTargetsInRadius(Vector3 position, float radius);
    }
}