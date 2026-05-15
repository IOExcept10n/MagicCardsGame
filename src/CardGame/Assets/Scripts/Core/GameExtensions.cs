using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public static class GameExtensions
    {
        public static T GetService<T>(this IGameServices services) where T : class => (T)services.GetService(typeof(T));

        public static T GetRequiredService<T>(this IGameServices services) where T : class => ThrowIfNUll((T)services.GetService(typeof(T)));

        private static T ThrowIfNUll<T>(T value) where T : class => value ?? throw new ArgumentNullException(nameof(value));
    }
}
