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
    [RequireComponent(typeof(CharacterControlComponent))]
    public class Character : MonoBehaviour, ITargetable
    {
        [SerializeField] private TargetLayers targetLayers;

        private readonly GameplayEventBus events = new();
        private readonly CharacterControlLock controlLock = new();
        private readonly List<CharacterComponent> characterComponents = new();

        private CombatContext combat;

        private MovementComponent movement;
        private SkillComponent skills;
        private CharacterControlComponent controller;
        private LifecycleComponent lifecycle;

        public GameplayEventBus Events => events;
        public CombatContext CombatContext => combat;
        public MovementComponent Movement => movement;
        public CharacterControlLock ControlLock => controlLock;
        public LifecycleComponent Lifecycle => lifecycle;
        public SkillComponent Skills => skills;
        public CharacterControlComponent Controller => controller;

        public Transform Transform => transform;

        public bool IsAlive => true;

        public TargetLayers TargetLayers => targetLayers;

        public void Initialize(CombatContext ctx)
        {
            combat = ctx;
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
                    case CharacterControlComponent controller:
                        this.controller = controller; break;
                }
            }

            foreach (var component in characterComponents)
                component.Initialize(this);
        }

        public T Get<T>() where T : CharacterComponent => characterComponents.OfType<T>().FirstOrDefault();
    }
}
