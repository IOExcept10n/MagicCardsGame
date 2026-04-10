using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models
{
    internal class CharacterState : IDisposable
    {
        public HealthModel Health { get; }
        public EffectsModel Effects { get; }
        public ManaModel Mana { get; }

        public CharacterState(Character character)
        {
            Health = new(character);
            Effects = new(character);
            Mana = new(character);
        }

        public void Dispose()
        {
            Health.Dispose();
            Effects.Dispose();
            Mana.Dispose();
        }
    }
}
