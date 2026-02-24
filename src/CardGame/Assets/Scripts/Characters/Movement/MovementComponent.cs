using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Methods;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Parameters;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement
{
    public abstract class MovementComponent : CharacterComponent, IMovement, IMovementModifierResolver
    {
        [SerializeField] private MovementParameters speedParameters;
        private List<ModifierStack> modifiers = new();
        private List<ParametersBase> parameters = new();

        public MovementParameters SpeedParameters { get => speedParameters; set => speedParameters = value; }

        public abstract bool IsMoving { get; }
        
        public abstract int HorizontalDirection { get; }

        protected override void Awake()
        {
            base.Awake();
            var builder = new MovementParamsBuilder(this);
            ConfigureParams(builder);
        }

        public abstract void Move(Vector2 direction);

        protected virtual void ConfigureParams(IMovementParamsBuilder builder) => builder.Use(SpeedParameters);

        public bool SupportsModifiers<T>() where T : struct, IMovementStats => modifiers.OfType<ModifierStack<T>>().Any();

        public ModifierStack<T> GetModifierStack<T>() where T : struct, IMovementStats => modifiers.OfType<ModifierStack<T>>().First();

        protected interface IMovementParamsBuilder
        {
            public IMovementParamsBuilder Use<TStats>(IMovementParameters<TStats> parameters) where TStats : struct, IMovementStats;
        }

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