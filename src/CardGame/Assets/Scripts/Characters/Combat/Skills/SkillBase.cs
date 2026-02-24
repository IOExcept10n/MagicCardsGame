using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    [Serializable]
    public abstract class SkillBase
    {
        public abstract ISkillFactory CreateFactory();
    }

    public abstract class SkillBase<TSelf> : SkillBase, ISkillProcess where TSelf : SkillBase<TSelf>, new()
    {
        public virtual bool IsFinished { get; protected set; }

        public override ISkillFactory CreateFactory() => new SkillFactory<TSelf>((TSelf)this);

        public virtual void Interrupt() => IsFinished = true;

        public abstract void Run(SkillContext context);

        public abstract void Tick(float deltaTime);

        protected virtual bool CanExecute(SkillContext context) => true;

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