using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Events;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime.Subsystems;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Mana;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime
{
    /// <summary>
    /// Core runtime component responsible for managing
    /// the full card lifecycle of a character.
    /// </summary>
    public class CardSystem : CharacterComponent
    {
        /// <summary>
        /// Maximum number of entries stored in card play history.
        /// </summary>
        public const int HistoryCapacity = 50;

        private readonly Deck deck;
        private readonly Hand hand;
        private readonly DiscardPile discard;
        private readonly TickTimer globalReshuffleTimer = new(5f, false);
        private readonly CardHistory history = new(HistoryCapacity);
        private readonly CardDrawController drawController;

        private bool isLockedSelf;

        /// <summary>
        /// Initializes internal subsystems and timers.
        /// </summary>
        public CardSystem()
        {
            drawController = new(this);
            hand = new();
            deck = new();
            discard = new();

            globalReshuffleTimer.OnElapsed += UnlockAfterReshuffle;
            globalReshuffleTimer.Stop();
        }

        /// <summary>
        /// Provides card blocking functionality.
        /// <br/>
        /// Allows:
        /// <list type="bullet">
        /// <item><description>Per-card blocking</description></item>
        /// <item><description>Global blocking</description></item>
        /// </list>
        /// </summary>
        public CardBlocker Blocker { get; } = new();

        /// <summary>
        /// Provides runtime cost evaluation and modifiers.
        /// </summary>
        public CardCostSystem CostSystem { get; } = new();

        /// <summary>
        /// Player hand collection.
        /// </summary>
        public ICardCollection Hand => hand;

        /// <summary>
        /// Draw deck collection.
        /// </summary>
        public ICardCollection Deck => deck;

        /// <summary>
        /// Discard pile collection.
        /// </summary>
        public ICardCollection DiscardPile => discard;

        /// <summary>
        /// Indicates whether the card system is globally locked.
        /// </summary>
        public bool IsLocked
        {
            get => isLockedSelf;
            set
            {
                isLockedSelf = value;
                Blocker.IsGloballyBlocked = value;
            }
        }

        /// <summary>
        /// Mana subsystem used during card execution.
        /// </summary>
        public ManaSystem ManaSystem { get; private set; }

        /// <summary>
        /// Responsible for executing card resolution pipeline.
        /// </summary>
        public CardResolver Resolver { get; } = new();

        /// <summary>
        /// Determines whether drawing is currently allowed.
        /// </summary>
        public bool CanDraw() => hand.Limit.CanDraw(hand.Count);

        /// <summary>
        /// Attempts to draw a single card.
        /// </summary>
        /// <returns>
        /// True if a card draw was initiated; otherwise false.
        /// </returns>
        public bool TryDrawOne()
        {
            if (CanDraw())
            {
                Draw(1);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Draws a specified number of cards.
        /// </summary>
        public void Draw(int amount)
        {
            //Debug.Log($"Drawing {amount} card(-s).");

            for (int i = 0; i < amount; i++)
            {
                var card = deck.Draw(discard, CharacterContext.Rng, Character);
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

        /// <summary>
        /// Conducts a global reshuffle by first removing all cards from the hand
        /// and publishing discard events for those cards.
        /// It then clears the discard pile and moves the cards back to the deck.
        /// </summary>
        /// <remarks>
        /// Current implementation re-adds cleared discard cards back into discard.
        /// If full reshuffle into deck is intended, this logic should be reviewed.
        /// </remarks>
        public void GlobalReshuffle()
        {
            var handCards = hand.RemoveAll(_ => true);
            handCards.ForEach(x =>
                Character.Events.Publish<CardDiscardedEvent>(
                    new(Character.gameObject, x)));

            var discardCards = discard.RemoveAll(_ => true);

            handCards.ForEach(deck.Add);
            discardCards.ForEach(discard.Add);

            deck.Shuffle(Character.CharacterContext.Rng, Character);

            IsLocked = true;
            globalReshuffleTimer.Reset();
        }

        public override void Initialize(Character character)
        {
            base.Initialize(character);
            ManaSystem = character.Get<ManaSystem>();
        }

        /// <summary>
        /// Initializes deck using provided card definitions.
        /// <br/><br/>
        /// Process:
        /// <list type="bullet">
        /// <item><description>Clear deck, hand, and discard</description></item>
        /// <item><description>Create CardInstance for each definition</description></item>
        /// <item><description>Shuffle deck</description></item>
        /// <item><description>Draw base soft limit</description></item>
        /// </list>
        /// </summary>
        public void InitializeDeck(IEnumerable<CardDefinition> cards)
        {
            deck.Clear();
            discard.Clear();
            hand.Clear();

            foreach (var def in cards)
                deck.Add(new CardInstance(def));

            deck.Shuffle(CharacterContext.Rng, Character);
            Draw(CardLimit.BaseSoft);
        }

        /// <summary>
        /// Attempts to play a card.
        /// <br/><br/>
        /// Flow:
        /// <list type="bullet">
        /// <item><description>Validate card exists in hand</description></item>
        /// <item><description>Build execution context</description></item>
        /// <item><description>Execute via resolver</description></item>
        /// <item><description>Record history on success</description></item>
        /// </list>
        /// </summary>
        /// <example>
        /// var success = cardSystem.TryPlay(card, inputData);
        /// </example>
        public bool TryPlay(CardInstance card, CardInputData input)
        {
            if (!hand.Contains(card))
                return false;

            var ctx = BuildContext(card, input);

            if (Resolver.Execute(ctx))
            {
                history.Add(card, CharacterContext.CurrentTime);
                return true;
            }

            return false;
        }

        public bool CanAfford(CardInstance card) => Resolver.CanAfford(BuildContext(card, default));

        /// <summary>
        /// Checks if a card can be played with specified input.
        /// </summary>
        /// <param name="card">A card instance to check.</param>
        /// <param name="input">User input to build execution context with.</param>
        /// <returns></returns>
        public bool CanPlay(CardInstance card, CardInputData input)
        {
            if (!hand.Contains(card))
                return false;

            var ctx = BuildContext(card, input);

            if (!Resolver.CanExecute(ctx))
                return false;

            return true;
        }

        /// <summary>
        /// Updates internal timers and draw controller.
        /// <br/>
        /// Skipped when system is locked.
        /// </summary>
        public void Update()
        {
            if (IsLocked)
                return;

            drawController.Tick(Time.deltaTime);
            globalReshuffleTimer.Tick(Time.deltaTime);
        }

        /// <summary>
        /// Builds execution context used by resolver.
        /// </summary>
        public CardExecutionContext BuildContext(
            CardInstance card,
            CardInputData input)
        {
            return new CardExecutionContext
            {
                Source = Character,
                Target = input.Target != null ? input.Target : gameObject,
                Destination = input.Destination,
                Card = card,

                CardSystem = this,
                SkillChecker = Character.Get<SkillComponent>(),
                ManaSystem = ManaSystem,
                SkillInputReceiver = Character.Get<CharacterControlComponent>().GetSkillInputReceiver(),
                ControlLock = Character.ControlLock,

                BlockSystem = Blocker,
                CostSystem = CostSystem,

                Hand = hand,
                DiscardPile = discard,

                History = history,

                Rng = CharacterContext.Rng
            };
        }

        private void UnlockAfterReshuffle()
        {
            IsLocked = false;
            Draw(CardLimit.BaseSoft);
        }
    }
}