using System.Collections.Generic;
using System.Collections.ObjectModel;
using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States
{
    public class StateContainer : ReadOnlyCollection<StoredState>
    {
        public StateContainer(IList<StoredState> list) : base(list) => list.ForEach(x => x.Attach(this));
    }
}
