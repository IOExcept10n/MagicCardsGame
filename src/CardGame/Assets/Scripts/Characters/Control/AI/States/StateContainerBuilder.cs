using System;
using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States
{
    public class StateContainerBuilder
    {
        private readonly List<StoredState> states = new();
        private AIContext context;

        public StateContainerBuilder SetContext(AIContext context)
        {
            this.context = context;
            return this;
        }

        public StateContainerBuilder AddState<TState>() where TState : StoredState => AddState(typeof(TState));

        public StateContainerBuilder AddState(Type stateType)
        {
            states.Add((StoredState)Activator.CreateInstance(stateType, context));
            return this;
        }

        public StateContainerBuilder AddState(StoredState state)
        {
            states.Add(state);
            return this;
        }

        public StateContainer Build() => new(states);
    }
}
