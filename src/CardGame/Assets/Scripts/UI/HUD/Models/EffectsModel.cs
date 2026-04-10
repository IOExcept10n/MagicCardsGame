using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Events;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models
{
    internal class EffectsModel : ModelBase
    {
        public IEnumerable<IReadOnlyEffectInstance> Effects => character.Effects.ActiveEffects;

        public EffectsModel(Character character) : base(character)
        {
            Subscribe<EffectAppliedEvent>(e => OnValueChanged());
            Subscribe<EffectRemovedEvent>(e => OnValueChanged());
        }
    }
}
