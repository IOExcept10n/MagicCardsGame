using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data
{
    [CreateAssetMenu(menuName = "Cards/Card Definition")]
    public class CardDefinition : ScriptableObject
    {
        [Header("General Info")]
        [SerializeField] private string id;
        [SerializeField] private string title;
        [SerializeField] private Sprite icon;
        [SerializeField] private CardType type;

        [Header("Balance")]
        [SerializeField] private int cost;

        [Header("Behavior")]
        [SerializeField] private CardExecutionDefinition execution;
        [SerializeField] private CardTags tags;
        [SerializeField] private CardTargeting targetingType;

        public string Id => id;

        public string Title => title;

        public Sprite Icon => icon;

        public CardType Type => type;

        public int Cost => cost;

        public CardExecutionDefinition Execution => execution;

        public CardTags Tags => tags;

        public CardTargeting TargetingType => targetingType;
    }
}
