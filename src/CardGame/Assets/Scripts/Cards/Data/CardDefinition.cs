using System.Collections.Generic;
using UnityEngine;

namespace MIDIFrogs.CardGame.Cards.Data
{
    public class CardDefinition : ScriptableObject
    {
        [Header("General Info")]
        [SerializeField] private string id;
        [SerializeField] private string title;
        [SerializeField] private Sprite icon;

        [Header("Balance")]
        [SerializeField] private int cost;

        [Header("Behavior")]
        [SerializeField] private CardExecutionDefinition execution;
        [SerializeField] private CardTags tags;
        [SerializeField] private CardTargeting targetingType;

        public string Id => id;

        public string Title => title;

        public Sprite Icon => icon;

        public int Cost => cost;

        public CardExecutionDefinition Execution => execution;

        public CardTags Tags => tags;

        public CardTargeting TargetingType => targetingType;
    }
}
