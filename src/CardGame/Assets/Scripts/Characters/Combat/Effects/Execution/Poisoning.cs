using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects.Execution
{
    [Serializable]
    public class PoisoningEffect : EffectBase<PoisoningEffect>
    {
        [SerializeField] private float damagePerSecond = 5f;

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);

            if (Target != null)
            {
                Target.Lifecycle.Health.ApplyDamage(
                new DamageContext
                {
                    Source = null, // Poison damage may not have a specific source
                    Amount = damagePerSecond * deltaTime,
                    Type = DamageType.Physical,
                    //DeltaTime = 0f,
                    //IsTimeBased = false
                });
            }
        }
    }
}
