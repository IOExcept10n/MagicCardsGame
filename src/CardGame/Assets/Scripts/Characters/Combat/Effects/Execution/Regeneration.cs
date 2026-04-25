using PlasticPipe.PlasticProtocol.Messages;
using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects.Execution
{
    [Serializable]
    public class RegenerationEffect : EffectBase<RegenerationEffect>
    {
        public float healthPerSecond = 3f;

        public override void OnApply()
        {
            base.OnApply();
            // Optionally, you can add an initial heal here when the effect is applied
            // Target.Lifecycle.Health.Heal(healthPerSecond); // Heal immediately on apply if desired
        }

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);

            Target.Lifecycle.Health.Heal(healthPerSecond * deltaTime); // Heal based on the time elapsed
        }
    }
}
