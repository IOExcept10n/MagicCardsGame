using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using System;
using UnityEngine;
using static Unity.Cinemachine.CinemachineFreeLookModifier;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects.Execution
{
    [Serializable]
    public class IncreaseSpeedEffect : EffectBase<IncreaseSpeedEffect>
    {
        [SerializeField] private float speedIncreasePercent = 0.5f; // Example value, can be set in the inspector
        private SpeedModifier modifier;
        public override void OnApply()
        {
            modifier = new SpeedModifier(speedIncreasePercent);
            Target.Movement.GetModifierStack<MovementStats>().Add(modifier);

            Debug.Log($"Applied IncreaseSpeedEffect to {Source.name}, increasing speed by {speedIncreasePercent}");
        }
        public override void OnRemove()
        {
            Target.Movement.GetModifierStack<MovementStats>().Remove(modifier);

            Debug.Log($"Removed IncreaseSpeedEffect from {Source.name}, decreasing speed by {speedIncreasePercent}");
        }
    }
}
