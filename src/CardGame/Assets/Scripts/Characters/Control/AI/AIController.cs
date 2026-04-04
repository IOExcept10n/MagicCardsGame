using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat;
using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI
{
    public class AIController
    {
        private readonly AIStateMachine fsm;
        private readonly AIPerception perception;
        private readonly TickTimer decisionTimer;
        private readonly AIContext aiContext;

        private SkillRequest? skill;

        public AIController(AIStateMachine fsm, AIPerception perception, AIContext aiContext, float decisionInterval = 0.1f)
        {
            this.fsm = fsm;
            this.perception = perception;
            this.aiContext = aiContext;

            decisionTimer = new(decisionInterval, true);
            // Needed to make all enemies decide in different time spans, but determinisic
            decisionTimer.Tick(aiContext.CharacterContext.Rng.Range(0, decisionInterval));
            decisionTimer.OnElapsed += OnDecide;
        }

        public MovementIntent Movement { get; private set; }

        public void Tick(float deltaTime)
        {
            decisionTimer.Tick(deltaTime);
        }

        public bool TryConsumeSkill(out SkillRequest request)
        {
            if (skill.HasValue)
            {
                request = skill.Value;
                skill = null;
                return true;
            }

            request = default;
            return false;
        }

        private void OnDecide()
        {
            perception.Update(aiContext, decisionTimer.ElapsedTime);
            var decision = fsm.Decide(decisionTimer.ElapsedTime);

            Movement = decision.Movement;

            if (decision.Skill.HasValue)
                skill = decision.Skill.Value;
        }
    }
}