using System;
using System.Linq;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States
{
    [Serializable]
    public abstract class StoredState : AIState
    {
        protected StoredState(AIContext context) : base(context)
        {
        }

        protected StateContainer States { get; private set; }

        public virtual void Attach(StateContainer container) => States = container;

        protected virtual T SwitchState<T>() where T : StoredState => States.OfType<T>().FirstOrDefault();

        protected virtual T SwitchStateIf<T>(bool condition) where T : StoredState => condition ? SwitchState<T>() : null;
    }
}
