using System;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.DialogSystem.Core;
using MIDIFrogs.DialogSystem.Unity.Data;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.Actions
{
    [CreateAssetMenu(menuName = "Dialog System/Actions/Add Card")]
    public class AddCardAction : ActionAsset
    {
        [SerializeField] private CardDefinition cardToAdd;
        [SerializeField] private int count = 1;

        public override IDialogAction Create() => new AddCard(cardToAdd, count);

        private class AddCard : IDialogAction
        {
            private readonly CardDefinition cardToAdd;
            private readonly int count;

            public AddCard(CardDefinition cardToAdd, int count)
            {
                this.cardToAdd = cardToAdd;
                this.count = count;
            }

            public void Execute(IDialogContext context)
            {
                var accessor = DialogContextRouter.Cards;
                if (!accessor.TryGet(context, cardToAdd, out var cards))
                {
                    cards = new();
                    accessor.Set(context, cardToAdd, cards);
                }

                for (int i = 0; i < count; i++)
                    cards.Add(new(Guid.NewGuid()));
            }
        }
    }
}
