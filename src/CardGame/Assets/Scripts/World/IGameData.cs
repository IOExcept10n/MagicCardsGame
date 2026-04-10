using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.World
{
    public interface IGameData
    {
        IDefinitionDatabase<CardDefinition> Cards { get; }
        IDefinitionDatabase<SkillDefinition> Skills { get; }
        IDefinitionDatabase<EffectDefinition> Effects { get; }
    }
}
