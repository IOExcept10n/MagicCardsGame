using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects
{
    [CreateAssetMenu(menuName = "GameData/Effect Database")]
    public class EffectDatabaseAsset : ScriptableObject
    {
        [SerializeField] private List<EffectDefinition> effects;

        public IDefinitionDatabase<EffectDefinition> Create()
            => new DefinitionDatabase<EffectDefinition>(effects);
    }
}
