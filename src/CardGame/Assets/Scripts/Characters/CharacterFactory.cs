using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Configuration;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters
{
    public static class CharacterFactory
    {
        private static readonly CharactersRegistry characters = new();
        private static CharacterContext characterContext;
        private static volatile bool isInitialized;

        public static CharacterContext CharacterContext => characterContext;

        public static void Initialize(IGameDatabase gameDatabase)
        {
            characterContext = new(new(), characters, gameDatabase);
            isInitialized = true;
        }

        public static void Clear()
        {
            characters.Clear();
        }

        public static Character SummonEnemy(SummonConfiguration config, Vector3 position, AIZones zones)
        {
            Debug.Assert(isInitialized);
            if (!isInitialized)
                return null;
            Debug.Assert(config != null);
            if (config == null)
                return null;

            var character = Object.Instantiate(config.Prefab, position, Quaternion.identity);

            character.Initialize(characterContext);
            characters.AddCharacter(character);

            if (config.AIConfiguration != null)
            {
                var perception = config.AIConfiguration.Perception;
                var aiContext = new AIContext(character, characterContext, perception, config.AIConfiguration.VisionParams, config.AIConfiguration.Params, zones);

                var stateContainerBuilder = new StateContainerBuilder()
                    .SetContext(aiContext);

                if (config.AIConfiguration.StateTypes.Count > 0)
                {
                    foreach (var stateType in config.AIConfiguration.StateTypes)
                        stateContainerBuilder.AddState(stateType);
                }
                else
                {
                    Debug.LogWarning("AI configuration does not contain any state, using fallback idle state for control.");
                    stateContainerBuilder.AddState<FallbackIdleState>();
                }

                var stateContainer = stateContainerBuilder.Build();

                var fsm = new AIStateMachine();
                fsm.SetState(stateContainer[0]);

                var aiController = new AIController(fsm, perception, aiContext);

                character.Controller.SetControlSource(new AIControlSource(aiController));
            }
            else
            {
                Debug.LogWarning("AI configuration is not configured, character will not contain any control source.");
            }

            if (config.SkillsCollection != null)
            {
                config.SkillsCollection.AvailableSkills.ForEach(character.Skills.AddSkill);
            }
            return character;
        }

        public static Character SummonPlayer(SummonConfiguration config, ICharacterControlSource inputSource, Vector3 position)
        {
            Debug.Assert(isInitialized);
            if (!isInitialized)
                return null;
            Debug.Assert(config != null);
            if (config == null)
                return null;
            var player = Object.Instantiate(config.Prefab, position, Quaternion.identity);

            player.Initialize(characterContext);
            characters.AddCharacter(player);

            player.Controller.SetControlSource(inputSource);
            config.SkillsCollection.AvailableSkills.ForEach(player.Skills.AddSkill);

            return player;
        }

        private class FallbackIdleState : StoredState
        {
            public FallbackIdleState(AIContext context) : base(context)
            {
            }

            public override AIDecision Decide(float deltaTime) => AIDecision.Idle;
        }

        private class CharactersRegistry : IUnitRegistry
        {
            private readonly List<ITargetable> targets = new();
            private readonly List<Character> characters = new();

            public IReadOnlyList<ITargetable> WorldTargetsRegistry => targets;

            public IReadOnlyList<Character> WorldCharacterRegistry => characters;

            public IEnumerable<ITargetable> GetTargetsInRadius(Vector3 position, float radius) => targets.Where(x => Vector2.SqrMagnitude(x.Transform.position - position) <= radius * radius);

            public void AddCharacter(Character c)
            {
                AddTarget(c);
                characters.Add(c);
                c.Lifecycle.OnDeath += () => RemoveCharacter(c);
            }

            private void RemoveCharacter(Character c)
            {
                RemoveTarget(c);
                characters.Remove(c);
            }

            public void AddTarget(ITargetable target) => targets.Add(target);
            public void RemoveTarget(ITargetable target) => targets.Remove(target);

            public void Clear()
            {
                targets.Clear();
                characters.Clear();
            }
        }
    }
}
