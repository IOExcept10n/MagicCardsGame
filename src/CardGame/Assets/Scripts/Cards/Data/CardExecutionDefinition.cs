using UnityEngine;

namespace MIDIFrogs.CardGame.Cards.Data
{
    public abstract class CardExecutionDefinition : ScriptableObject
    {
        public abstract void Execute(CardExecutionContext ctx);
    }
}
