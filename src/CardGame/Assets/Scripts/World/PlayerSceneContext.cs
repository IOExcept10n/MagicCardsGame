using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Configuration;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Input;
using MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Player;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World
{
    [RequireComponent(typeof(IPlayerUIBinder))]
    public class PlayerSceneContext : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] private SummonConfiguration playerConfig;
        [SerializeField] private PlayerInputAdapter inputAdapter;

        private IPlayerUIBinder uiBinder;

        private void Awake()
        {
            uiBinder = GetComponent<IPlayerUIBinder>();
        }

        public Character SpawnPlayer(Vector3? position)
        {
            return Game.Services.GetRequiredService<CharacterFactory>().SummonPlayer(
                playerConfig,
                new PlayerInputControlSource(inputAdapter),
                position ?? transform.position
            );
        }

        public void CompletePlayerSetup(Character player) => uiBinder.BindPlayer(player);
    }
}
