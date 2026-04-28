using System;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.DialogSystem.Core;
using MIDIFrogs.DialogSystem.Unity.Data;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.Actions
{
    [CreateAssetMenu(menuName = "Dialog System/Actions/Add Card Collection")]
    public class AddCardCollection : ActionAsset
    {
        [SerializeField] private List<CardDefinition> cardsToAdd;

        public override IDialogAction Create() => new AddCards(cardsToAdd);

        private class AddCards : IDialogAction
        {
            private readonly List<CardDefinition> cardsToAdd;

            public AddCards(List<CardDefinition> cardsToAdd)
            {
                this.cardsToAdd = cardsToAdd;
            }

            public void Execute(IDialogContext context)
            {
                foreach (var card in cardsToAdd)
                {
                    if (!DialogContextRouter.Cards.TryGet(context, card, out var cards))
                    {
                        cards = new();
                        DialogContextRouter.Cards.Set(context, card, cards);
                    }
                    cards.Add(new(Guid.NewGuid()));
                }
            }
        }
    }
}
