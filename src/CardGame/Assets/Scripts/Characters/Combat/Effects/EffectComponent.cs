using System;
using System.Collections.Generic;
using System.Linq;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects
{
    public class EffectComponent : CharacterComponent
    {
        private readonly List<IEffectInstance> activeEffects = new();

        public void ApplyEffect(EffectDefinition definition, EffectContext context)
        {
            if (!CanApply(definition, context))
                return;

            var effect = definition.CreateInstance();
            effect.Initialize(definition, context);

            if (definition.Duration != 0)
            {
                activeEffects.Add(effect);
                effect.OnApply();
            }
        }

        private void Update()
        {
            for (int i = activeEffects.Count - 1; i >= 0; i--)
            {
                var effect = activeEffects[i];

                effect.Tick(CharacterContext.DeltaTime);

                if (effect.IsFinished)
                {
                    effect.OnRemove();
                    activeEffects.RemoveAt(i);
                }
            }
        }

        public void ClearEffects(Func<IEffectInstance, bool> predicate)
        {
            for (int i = activeEffects.Count - 1; i >= 0; i--)
            {
                var effect = activeEffects[i];
                if (predicate(effect))
                {
                    effect.Interrupt();
                    effect.OnRemove();
                    activeEffects.RemoveAt(i);
                }
            }
        }

        public void ClearEffects() => ClearEffects(x => !x.IsFinished);

        private bool CanApply(EffectDefinition def, EffectContext ctx)
        {
            var existing = activeEffects
                .FirstOrDefault(e => e.Definition == def);

            if (existing == null)
                return true;

            switch (def.StackingPolicy)
            {
                case EffectStackingPolicy.Ignore:
                    return false;

                case EffectStackingPolicy.Refresh:
                    existing.Refresh(ctx);
                    return false;

                case EffectStackingPolicy.Replace:
                    existing.Interrupt();
                    return true;
            }

            return true;
        }
    }
}
