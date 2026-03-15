namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control
{
    public interface ICharacterControlSource
    {
        void Tick(float deltaTime);

        MovementIntent CurrentMovementIntent { get; }

        bool TryConsumeSkillRequest(out SkillRequest request);
    }
}
