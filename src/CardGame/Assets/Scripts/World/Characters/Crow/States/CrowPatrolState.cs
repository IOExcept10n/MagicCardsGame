using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Bee;
using MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Bee.States;
using MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Hog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Crow.States
{
    internal class CrowPatrolState : PatrolState
    {
        private float changeDirectionTimer;

        public override void Enter()
        {
            changeDirectionTimer = 0;
        }

        public CrowPatrolState(AIContext context) : base(context) { }
        public override AIState CheckTransitions(float deltaTime)
        {
            if (Context.Vision.PriorityTarget != null)
                return SwitchState<CrowChaseState>();
            return base.CheckTransitions(deltaTime);
        }

        public override AIDecision Decide(float deltaTime)
        {
            changeDirectionTimer += deltaTime;

            if (!Context.IsInPatrolZone())
                return AIDecision.Move(Context.DirectionToPatrolCenter());

            if (changeDirectionTimer >= Context.GetParameters<CrowAIParams>().DirectionChangeInterval)
            {
                var randomVector = new Vector2(
                    UnityEngine.Random.Range(-1f, 1f),
                    UnityEngine.Random.Range(-1f, 1f)
                ).normalized;

                return AIDecision.Move(randomVector);
            }

            return base.Decide(deltaTime);
        }
    }
}