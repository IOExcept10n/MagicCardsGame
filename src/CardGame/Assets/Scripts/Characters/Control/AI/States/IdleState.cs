namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States
{
    public class IdleState : TemporaryState<PatrolState>
    {
        public IdleState(AIContext context) : base(context, context.GetParameters<AIParams>().IdleDuration)
        {
        }
    }
}
