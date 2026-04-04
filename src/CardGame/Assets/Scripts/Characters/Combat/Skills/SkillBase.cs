using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    /// <summary>
    /// Base class for all skill definitions.
    /// <br/>
    /// Provides a method to create a skill factory for runtime execution.
    /// </summary>
    [Serializable]
    public abstract class SkillBase
    {
        /// <summary>
        /// Creates a new skill factory for this skill.
        /// <br/>
        /// The factory produces runtime instances of the skill as <see cref="ISkillProcess"/>.
        /// </summary>
        /// <returns>An <see cref="ISkillFactory"/> for executing the skill.</returns>
        public abstract ISkillFactory CreateFactory();
    }

    /// <summary>
    /// Generic base class for skills with runtime execution and cloning support.
    /// <br/>
    /// Implements <see cref="ISkillProcess"/> for ticking and interrupting.
    /// </summary>
    /// <typeparam name="TSelf">The concrete skill type deriving from this class.</typeparam>
    public abstract class SkillBase<TSelf> : SkillBase, ICloneable, ISkillProcess where TSelf : SkillBase<TSelf>, new()
    {
        /// <summary>
        /// Indicates whether the skill process has finished execution.
        /// </summary>
        public virtual bool IsFinished { get; protected set; }

        /// <summary>
        /// Creates a factory that can produce runtime instances of this skill.
        /// </summary>
        /// <returns>An <see cref="ISkillFactory"/> for the skill.</returns>
        public override ISkillFactory CreateFactory() => new SkillFactory<TSelf>((TSelf)this);

        /// <summary>
        /// Interrupts the skill, marking it as finished.
        /// </summary>
        public virtual void Interrupt() => IsFinished = true;

        /// <summary>
        /// Runs the skill immediately with the specified context.
        /// </summary>
        /// <param name="context">Skill execution context.</param>
        public abstract void Run(SkillContext context);

        /// <summary>
        /// Advances the skill's state by the specified delta time.
        /// </summary>
        /// <param name="deltaTime">Time in seconds since the last tick.</param>
        public abstract void Tick(float deltaTime);

        /// <summary>
        /// Determines whether the skill can execute in the given context.
        /// <br/>
        /// Can be overridden by derived skills for conditional execution.
        /// </summary>
        /// <param name="context">Skill execution context.</param>
        /// <returns>True if the skill can execute; otherwise, false.</returns>
        protected virtual bool CanExecute(SkillContext context) => true;

        /// <summary>
        /// Produces a clone of this skill instance for runtime use.
        /// <br/>
        /// Warning: if the class contains reference-type fields, override this method to avoid shared state.
        /// </summary>
        /// <returns>A cloned <typeparamref name="TSelf"/> instance.</returns>
        protected virtual TSelf Clone()
        {
#if UNITY_EDITOR
            bool cloneOverridden =
                GetType().GetMethod(nameof(Clone), BindingFlags.Instance | BindingFlags.NonPublic)
                    ?.DeclaringType != typeof(SkillBase<TSelf>);

            bool hasSuspiciousFields =
                typeof(TSelf)
                    .GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                    .Any(f =>
                        !f.FieldType.IsValueType &&
                        f.FieldType != typeof(string) &&
                        !typeof(UnityEngine.Object).IsAssignableFrom(f.FieldType)
                    );

            if (!cloneOverridden && hasSuspiciousFields)
            {
                Debug.LogWarning(
                    $"{GetType().Name} has reference-type fields and does not override Clone(). " +
                    $"This may cause shared runtime state between skill instances."
                );
            }
#endif
            return (TSelf)MemberwiseClone();
        }

        /// <inheritdoc/>
        object ICloneable.Clone() => Clone();

        /// <summary>
        /// Internal factory for producing cloned skill instances.
        /// </summary>
        /// <typeparam name="TPrototype">The concrete skill type.</typeparam>
        private class SkillFactory<TPrototype> : ISkillFactory where TPrototype : SkillBase<TPrototype>, new()
        {
            private readonly TPrototype prototype;

            public SkillFactory(TPrototype prototype) => this.prototype = prototype;

            public bool CanExecute(SkillContext context) => prototype.CanExecute(context);

            public ISkillProcess Execute(SkillContext context)
            {
                TPrototype proc = prototype.Clone();
                proc.Run(context);
                return proc;
            }
        }
    }
}
