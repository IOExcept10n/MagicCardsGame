using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters
{
    [RequireComponent(typeof(MovementComponent))]
    [RequireComponent(typeof(CombatComponent))]
    [RequireComponent(typeof(EffectComponent))]
    [RequireComponent(typeof(SkillComponent))]
    [RequireComponent(typeof(LifecycleComponent))]
    [RequireComponent(typeof(CharacterControlComponent))]
    public class Character : MonoBehaviour, ITargetable
    {
        private readonly List<CharacterComponent> characterComponents = new();
        private readonly CharacterControlLock controlLock = new();
        private readonly GameplayEventBus events = new();

        [SerializeField] private TargetLayers targetLayers;

        // Shared character context.
        private CharacterContext characterContext;

        private CombatComponent combat;
        private CharacterControlComponent controller;
        private EffectComponent effects;
        private LifecycleComponent lifecycle;
        private MovementComponent movement;
        private SkillComponent skills;

        public CharacterContext CharacterContext => characterContext;

        public CombatComponent Combat => combat;
        public CharacterControlComponent Controller => controller;
        public CharacterControlLock ControlLock => controlLock;
        public EffectComponent Effects => effects;
        public GameplayEventBus Events => events;
        public LifecycleComponent Lifecycle => lifecycle;
        public MovementComponent Movement => movement;
        public SkillComponent Skills => skills;
        
        public bool IsAlive => Lifecycle.IsAlive;
        public TargetLayers TargetLayers => targetLayers;
        public Transform Transform => transform;

        public T Get<T>() where T : CharacterComponent => characterComponents.OfType<T>().FirstOrDefault();

        public void Initialize(CharacterContext ctx)
        {
            characterContext = ctx;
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
                    case CombatComponent combat:
                        this.combat = combat; break;
                    case EffectComponent effects:
                        this.effects = effects; break;
                }
            }

            foreach (var component in characterComponents)
                component.Initialize(this);
        }
    }
}
