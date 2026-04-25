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
            if (ctx.Target == null)
                Debug.Log("Target is NULL!");

            if (ctx.Source == null)
                Debug.Log("Source is NULL!");
            else
            {
                Debug.Log($"Source is {ctx.Source.name}");
            }

            /*if (ctx.Target.TryGetComponent<Character>(out var character))
                character.Effects.ApplyEffect(effect, new()
                {
                    Level = level,
                    Source = ctx.Source,
                    Target = ctx.Target.GetComponent<Character>(),
                }); временно убрал*/
            if (ctx.Source.TryGetComponent<Character>(out var sourceCharacter))
                sourceCharacter.Effects.ApplyEffect(effect, new()
                {
                    Level = level,
                    Source = ctx.Source,
                    Target = ctx.Source.GetComponent<Character>(),
                });
                Debug.Log($"Applying effect {effect.name} to {ctx.Source.name}");
        } //—корее всего, нужно будет определ€ть цель эффекта в редакторе, а не всегда примен€ть его к кастующему персонажу. Ќо пока так, чтобы карты работали
    }
}

