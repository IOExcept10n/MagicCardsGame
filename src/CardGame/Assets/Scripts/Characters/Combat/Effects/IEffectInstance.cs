using System;
using System.Collections.Generic;
using System.Text;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects
{
    public interface IEffectInstance
    {
        EffectDefinition Definition { get; }

        bool IsFinished { get; }

        void Initialize(EffectDefinition definition, EffectContext ctx);
        void OnApply();
        void OnRemove();

        void Interrupt();
        void Refresh(EffectContext ctx);
        void Tick(float deltaTime);
    }
}
