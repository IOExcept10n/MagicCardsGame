using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control;
using MIDIFrogs.CardGame.Assets.Scripts.Input;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Player
{
    public class PlayerInputControlSource : ICharacterControlSource, ISkillInputReceiver
    {
        private readonly PlayerInputAdapter input;

        private MovementIntent movement;
        private SkillRequest? skill;

        public PlayerInputControlSource(PlayerInputAdapter input)
        {
            this.input = input;
        }

        public MovementIntent CurrentMovementIntent => movement;

        public void Tick(float deltaTime)
        {
            movement.MoveDirection = input.Move;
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

        public void RequestSkill(SkillDefinition skill, SkillContext context)
        {
            this.skill = new SkillRequest(skill, context);
        }
    }
}
