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
            Debug.Assert(ctx.Target != null, "Target is NULL!");
            Debug.Assert(ctx.Source != null, "Source is NULL!");
            Debug.Log($"Source is {ctx.Source.name}");

            if (ctx.Source.TryGetComponent<Character>(out var sourceCharacter))
                sourceCharacter.Effects.ApplyEffect(effect, new()
                {
                    Level = level,
                    Source = ctx.Source,
                    Target = ctx.Target.GetComponent<Character>(),
                });
                Debug.Log($"Applying effect {effect.name} to {ctx.Source.name}");
        }
    }
}

