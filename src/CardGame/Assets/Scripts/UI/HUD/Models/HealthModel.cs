using MIDIFrogs.CardGame.Assets.Scripts.Characters.Events;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models
{
    internal class HealthModel : ModelBase
    {
        public int Current => (int)character.Lifecycle.Health.Current;
        public int Max => (int)character.Lifecycle.Health.Max;

        public HealthModel(Characters.Character character) : base(character)
        {
            Subscribe<DamageTakenEvent>(_ => OnValueChanged());
            Subscribe<HealedEvent>(_ => OnValueChanged());
        }
    }
}
