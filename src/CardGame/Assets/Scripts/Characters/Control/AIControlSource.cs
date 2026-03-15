using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control
{
    public class AIControlSource : ICharacterControlSource
    {
        private readonly AIController controller;

        private MovementIntent movement;
        private SkillRequest? skill;

        public AIControlSource(AIController controller)
        {
            this.controller = controller;
        }

        public MovementIntent CurrentMovementIntent => movement;

        public void Tick(float deltaTime)
        {
            controller.Tick(deltaTime);

            movement = controller.Movement;

            if (controller.TryConsumeSkill(out var skill))
                this.skill = skill;
        }

        public bool TryConsumeSkillRequest(out SkillRequest request)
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
    }
}