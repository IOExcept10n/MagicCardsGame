using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards
{
    internal class HackCardFiller : MonoBehaviour
    {
        public CardSystem CardSystem;
        public List<CardDefinition> CardsToAdd;

        private void Awake()
        {
            CardSystem.InitializeDeck(CardsToAdd);
        }
    }
}
