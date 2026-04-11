using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data
{
    public static class CardDefinitionExtensions
    {
        public static Color GetCardColor(this CardDefinition definition) => definition.Type switch
        {
            CardType.None => Color.white,
            CardType.Attack => Color.lightPink,
            CardType.Defense => Color.lightGreen,
            CardType.Technique => Color.lightSkyBlue,
            CardType.Special => Color.paleVioletRed,
            _ => Color.red,
        };
    }
}
