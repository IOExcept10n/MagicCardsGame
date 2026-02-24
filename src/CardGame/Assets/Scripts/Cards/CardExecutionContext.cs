using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards
{
    public class CardExecutionContext
    {
        public CardBlocker BlockSystem { get; set; }
        public CardSystem CardSystem { get; set; }
        public CardCostSystem CostSystem { get; set; }
        public Vector2? Destination { get; set; }
        public DiscardPile DiscardPile { get; set; }
        public EffectComponent EffectSystem { get; set; }
        public Hand Hand { get; set; }
        public ManaSystem ManaSystem { get; set; }
        public DeterministicRng Rng { get; set; }
        public SkillComponent SkillSystem { get; set; }
        public Character Source { get; set; }
        public GameObject Target { get; set; }
        public CardInstance Card { get; set; }
        public IReadOnlyCardHistory History { get; set; }
    }
}
