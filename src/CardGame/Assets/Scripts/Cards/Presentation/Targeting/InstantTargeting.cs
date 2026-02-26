namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation.Targeting
{
    public class InstantTargeting : TargetingMode
    {
        public override void Enter()
        {
        }

        public override void Exit()
        {
        }

        public override void Update()
        {
            if (panel.Input.CastPressed)
            {
                panel.PlaySelected(new(null, null));
            }
        }

        public override void TryReleaseCast() => panel.PlaySelected(new(null, null));
    }
}