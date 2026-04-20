using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement
{
    public abstract class MovementComponent : CharacterComponent, IMovement, IMovementModifierResolver
    {
        private List<ModifierStack> modifiers = new();
        private List<ParametersBase> parameters = new();

        [SerializeField] private MovementParameters speedParameters;

        protected interface IMovementParamsBuilder
        {
            public IMovementParamsBuilder Use<TStats>(IMovementParameters<TStats> parameters) where TStats : struct, IMovementStats;
        }

        public abstract int HorizontalDirection { get; }
        public abstract bool IsMoving { get; }
        public MovementParameters SpeedParameters { get => speedParameters; set => speedParameters = value; }

        public ModifierStack<T> GetModifierStack<T>() where T : struct, IMovementStats => modifiers.OfType<ModifierStack<T>>().First();

        public override void Initialize(Character character)
        {
            base.Initialize(character);
            var builder = new MovementParamsBuilder(this);
            ConfigureParams(builder);
        }

        public abstract void Move(Vector2 direction);

        public bool SupportsModifiers<T>() where T : struct, IMovementStats => modifiers.OfType<ModifierStack<T>>().Any();

        protected virtual void ConfigureParams(IMovementParamsBuilder builder) => builder.Use(SpeedParameters);

        protected TStats GetStats<TStats>() where TStats : struct, IMovementStats
        {
            var stats = parameters.OfType<IMovementParameters<TStats>>().First().Stats;
            var modified = modifiers.OfType<ModifierStack<TStats>>().First().ApplyAll(stats);
            return modified;
        }

        private class MovementParamsBuilder : IMovementParamsBuilder
        {
            private readonly MovementComponent movement;

            public MovementParamsBuilder(MovementComponent movement)
            {
                this.movement = movement;
            }

            public IMovementParamsBuilder Use<TStats>(IMovementParameters<TStats> parameters) where TStats : struct, IMovementStats
            {
                if (parameters is not ParametersBase p)
                    return this;
                movement.parameters.Add(p);
                var modifierStack = ModifierStack.Create<TStats>();
                movement.modifiers.Add(modifierStack);
                return this;
            }
        }
    }
}