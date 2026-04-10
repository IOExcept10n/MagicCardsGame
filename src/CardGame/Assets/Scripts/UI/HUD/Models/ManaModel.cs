using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Mana;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Events;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models
{
    internal class ManaModel : ModelBase
    {
        private readonly ManaSystem mana;

        public int Current => mana.Current;
        public int Max => mana.Max;

        public ManaModel(Character character) : base(character)
        {
            mana = character.Get<ManaSystem>();
            Subscribe<ManaSpentEvent>(_ => OnValueChanged());
            Subscribe<ManaRestoredEvent>(_ => OnValueChanged());
        }
    }
}
