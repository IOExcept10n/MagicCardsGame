using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control
{
    public class CharacterControlComponent : CharacterComponent
    {
        private ICharacterControlSource controlSource;

        private void Update()
        {
            if (controlSource == null)
                return;

            controlSource.Tick(Character.CharacterContext.DeltaTime);

            ApplyMovement();
            ApplyTriggers();
        }

        public void SetControlSource(ICharacterControlSource controlSource) => this.controlSource = controlSource;

        public ISkillInputReceiver GetSkillInputReceiver() => controlSource as ISkillInputReceiver;

        private void ApplyMovement()
        {
            var movementIntent = controlSource.CurrentMovementIntent;

            if (Character.Movement is IMovement movement)
                movement.Move(movementIntent.MoveDirection);
        }

        private void ApplyTriggers()
        {
            if (controlSource.TryConsumeSkillRequest(out var skill))
            {
                if (Character.Skills.CanUseSkill(skill.Skill, skill.Context))
                    Character.Skills.UseSkill(skill.Skill, skill.Context);
            }
        }
    }
}
