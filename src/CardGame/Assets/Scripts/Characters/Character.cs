using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters
{
    [RequireComponent(typeof(MovementComponent))]
    [RequireComponent(typeof(SkillComponent))]
    [RequireComponent(typeof(LifecycleComponent))]
    public class Character : MonoBehaviour, ITargetable
    {
        private readonly GameplayEventBus events = new();
        private readonly CombatContext combat = new();
        private readonly CharacterControlLock controlLock = new();
        private readonly List<CharacterComponent> characterComponents = new();

        private MovementComponent movement;
        private SkillComponent skills;
        private LifecycleComponent lifecycle;

        public GameplayEventBus Events => events;
        public CombatContext CombatContext => combat;
        public MovementComponent Movement => movement;
        public CharacterControlLock ControlLock => controlLock;
        public LifecycleComponent Lifecycle => lifecycle;
        public SkillComponent Skills => skills;

        public Transform Transform => transform;

        public bool IsAlive => true;

        private void Awake()
        {
            foreach (var component in GetComponentsInChildren<CharacterComponent>())
            {
                characterComponents.Add(component);
                switch (component)
                {
                    case MovementComponent movement:
                        this.movement = movement; break;
                    case SkillComponent skills:
                        this.skills = skills; break;
                    case LifecycleComponent lifecycle:
                        this.lifecycle = lifecycle; break;
                }
            }

            foreach (var component in characterComponents)
                component.Initialize(this);
        }

        public T Get<T>() where T : CharacterComponent => characterComponents.OfType<T>().FirstOrDefault();
    }
}
