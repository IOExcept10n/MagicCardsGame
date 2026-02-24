using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime
{
    public readonly struct CardInputData
    {
        public readonly GameObject Target;
        public readonly Vector2? Destination;

        public CardInputData(GameObject target, Vector2? destination)
        {
            Target = target;
            Destination = destination;
        }
    }
}
