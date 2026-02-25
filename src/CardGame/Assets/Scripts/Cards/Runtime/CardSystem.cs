using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime
{
    public class CardSystem : CharacterComponent
    {
        public const int HistoryCapacity = 50;

        private readonly Deck deck;
        private readonly Hand hand;
        private readonly DiscardPile discard;
        private readonly TickTimer globalReshuffleTimer = new(5f, false);
        private readonly CardHistory history = new(HistoryCapacity);
        private readonly CardDrawController drawController;
        private bool isLockedSelf;

        public CardSystem()
        {
            drawController = new(this);
            hand = new();
            deck = new();
            discard = new();
            globalReshuffleTimer.OnElapsed += UnlockAfterReshuffle;
            globalReshuffleTimer.Stop();
        }

        public CardBlocker Blocker { get; } = new();

        public CardCostSystem CostSystem { get; } = new();

        public float GlobalReshuffleDelay { get => globalReshuffleTimer.Interval; set => globalReshuffleTimer.Interval = value; }

        // These are presented as interfaces because they're controlled by this component directly and don't need explicit control.
        // However, you can add cards and remove them from these collections using unified interface.
        public ICardCollection Hand => hand;

        public ICardCollection Deck => deck;

        public ICardCollection DiscardPile => discard;

        public bool IsLocked
        {
            get => isLockedSelf;
            set
            {
                isLockedSelf = value;
                Blocker.IsGloballyBlocked = value;
            }
        }

        public ManaSystem ManaSystem { get; } = new();
        public CardResolver Resolver { get; } = new();

        public bool CanDraw() => hand.Limit.CanDraw(hand.Count);

        public bool TryDrawOne()
        {
            if (CanDraw())
            {
                Draw(1);
                return true;
            }
            return false;
        }

        public void Draw(int amount)
        {
            Debug.Log($"Drawing {amount} card(-s).");
            for (int i = 0; i < amount; i++)
            {
                var card = deck.Draw(discard, Character.CombatContext.Rng, Character);
                if (card == null)
                    return;

                hand.Add(card);
                while (hand.Limit.ExceedsHardLimit(hand.Count))
                {
                    card = hand.Pop();
                    discard.Add(card);
                }
            }
        }

        public void GlobalReshuffle()
        {
            var handCards = hand.RemoveAll(_ => true);
            handCards.ForEach(x => Character.Events.Publish<CardDiscardedEvent>(new(Character.gameObject, x)));
            var discardCards = discard.RemoveAll(_ => true);

            handCards.ForEach(deck.Add);
            discardCards.ForEach(discard.Add);

            deck.Shuffle(Character.CombatContext.Rng, Character);

            IsLocked = true;
            globalReshuffleTimer.Reset();
        }

        public void InitializeDeck(List<CardDefinition> cards)
        {
            deck.Clear();
            discard.Clear();
            hand.Clear();

            foreach (var def in cards)
                deck.Add(new CardInstance(def));

            deck.Shuffle(Character.CombatContext.Rng, Character);
            Draw(CardLimit.BaseSoft);
        }

        public bool TryPlay(CardInstance card, CardInputData input)
        {
            if (!hand.Contains(card))
                return false;

            var ctx = BuildContext(card, input);

            if (Resolver.Execute(ctx))
            {
                history.Add(card, Character.CombatContext.CurrentTime);
                return true;
            }

            return false;
        }

        public void Update()
        {
            if (IsLocked) return;
            drawController.Tick(Time.deltaTime);
            globalReshuffleTimer.Tick(Time.deltaTime);
        }

        public CardExecutionContext BuildContext(
            CardInstance card,
            CardInputData input)
        {
            return new CardExecutionContext
            {
                Source = Character,
                Target = input.Target,
                Destination = input.Destination,
                Card = card,

                CardSystem = this,
                SkillSystem = Character.Get<SkillComponent>(),
                EffectSystem = Character.Get<EffectComponent>(),
                ManaSystem = ManaSystem,

                BlockSystem = Blocker,
                CostSystem = CostSystem,

                Hand = hand,
                DiscardPile = discard,

                History = history,

                Rng = Character.CombatContext.Rng
            };
        }

        private void UnlockAfterReshuffle()
        {
            IsLocked = false;
            Draw(CardLimit.BaseSoft);
        }
    }
}