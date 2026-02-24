using MIDIFrogs.CardGame.Assets.Scripts.Cards;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data
{
    public abstract class CardExecutionDefinition : ScriptableObject
    {
        public abstract void Execute(CardExecutionContext ctx);
    }
}
