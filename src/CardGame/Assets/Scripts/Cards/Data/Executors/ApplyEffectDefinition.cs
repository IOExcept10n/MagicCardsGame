using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data.Executors
{
    /// <summary>
    /// Defines a type of the card execution that applies status effect to casting character.
    /// </summary>
    [CreateAssetMenu(menuName = "Cards/Executors/Apply Effect")]
    public class ApplyEffectDefinition : CardExecutionDefinition
    {
        [SerializeField] private EffectDefinition effect;
        [SerializeField] private int level;

        public override void Execute(CardExecutionContext ctx)
        {
            if (ctx.Target.TryGetComponent<Character>(out var character))
                character.Effects.ApplyEffect(effect, new()
                {
                    Level = level,
                    Source = ctx.Source,
                    Target = ctx.Target.GetComponent<Character>(),
                });
        }
    }
}
