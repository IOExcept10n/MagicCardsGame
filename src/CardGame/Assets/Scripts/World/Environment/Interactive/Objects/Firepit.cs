using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Health;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Mana;
using MIDIFrogs.CardGame.Assets.Scripts.World.Storage;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive.Objects
{
    public class Firepit : InteractiveObject
    {
        public override void Interact(Character player)
        {
            var health = player.Get<HealthComponent>();
            if (health != null)
            {
                float missing = health.Max - health.Current;
                if (missing > 0f) health.Heal(missing);
            }

            var mana = player.Get<ManaSystem>();
            if (mana != null)
            {
                int missing = mana.Max - mana.Current;
                if (missing > 0) mana.Restore(missing);
            }

            SaveManager.Instance.SaveGame(ObjectId);
            Debug.Log("Game saved successfully!");
        }

        public override string GetPrompt() => "Нажмите {0}, чтобы сохранить игру и отдохнуть.";
    }
}
