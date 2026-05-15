using System;
using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Settings;

namespace MIDIFrogs.CardGame.Assets.Scripts.World
{
    public class GameServicesProvider : IGameServices
    {
        private readonly List<object> serviceDescriptors;

        public GameServicesProvider(SettingsService settings, IGameDatabase gameDatabase)
        {
            Settings = settings;
            GameDatabase = gameDatabase;

            CharacterFactory = new();

            serviceDescriptors = new()
            {
                Settings,
                GameDatabase,
                CharacterFactory,
            };
        }

        public SettingsService Settings { get; }

        public CharacterFactory CharacterFactory { get; private set; }

        public IGameDatabase GameDatabase { get; }

        public void ClearCharacterContext()
        {
            serviceDescriptors.Remove(CharacterFactory);
            CharacterFactory = new();
            serviceDescriptors.Add(CharacterFactory);
        }

        public object GetService(Type serviceType) => serviceDescriptors.SingleOrDefault(x => serviceType.IsAssignableFrom(x.GetType()));
    }
}
