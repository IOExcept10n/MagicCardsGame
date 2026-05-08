using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects.Execution
{
    [Serializable]
    public class Stun : EffectBase<Stun>
    {
        public override void OnApply() => Target.ControlLock.LockAll();

        public override void OnRemove() => Target.ControlLock.Clear();
    }
}
