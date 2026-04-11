using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;

namespace MIDIFrogs.CardGame.Assets.Scripts.World
{
    public class GameData : IGameData, IGameDatabase
    {
        private readonly List<object> databases;

        public IDefinitionDatabase<CardDefinition> Cards { get; }
        public IDefinitionDatabase<SkillDefinition> Skills { get; }
        public IDefinitionDatabase<EffectDefinition> Effects { get; }
        public IDefinitionDatabase<ItemDefinition> Items { get; }

        public GameData(
            CardDatabaseAsset cardDb,
            SkillDatabaseAsset skillDb,
            EffectDatabaseAsset effectDb,
            ItemDatabaseAsset itemDb)
        {
            Cards = cardDb.Create();
            Skills = skillDb.Create();
            Effects = effectDb.Create();
            Items = itemDb.Create();
            databases = new()
            {
                Cards,
                Skills,
                Effects,
                Items,
            };
        }

        public IDefinitionDatabase<T> GetDatabase<T>() where T : IDefinition => databases.OfType<IDefinitionDatabase<T>>().Single();

        public bool TryGetDatabase<T>(out IDefinitionDatabase<T> database) where T : IDefinition
        {
            database = databases.OfType<IDefinitionDatabase<T>>().FirstOrDefault();
            return database != null;
        }
    }
}
