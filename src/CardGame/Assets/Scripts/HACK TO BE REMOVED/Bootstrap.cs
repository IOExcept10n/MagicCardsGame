using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Inventory.Items;
using MIDIFrogs.CardGame.Assets.Scripts.Settings;
using MIDIFrogs.CardGame.Assets.Scripts.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.HACK_TO_BE_REMOVED
{
    public class Bootstrap : MonoBehaviour
    {
        [Header("Database assets")]
        [SerializeField] private CardDatabaseAsset cardDatabase;
        [SerializeField] private SkillDatabaseAsset skillDatabase;
        [SerializeField] private EffectDatabaseAsset effectDatabase;
        [SerializeField] private ItemDatabaseAsset itemDatabase;

        [Header("Behavior")]
        [SerializeField] private SceneReference sceneToLoad;
        [SerializeField] private InputActionAsset inputAsset;

        public void Awake()
        {
            var gameDatabase = new GameData(cardDatabase, skillDatabase, effectDatabase, itemDatabase);
            CharacterFactory.Initialize(gameDatabase);
            DontDestroyOnLoad(gameObject);

            SettingsApplier.Apply(new SettingsService(inputAsset));

            StartCoroutine(SceneNavigator.BeginLoadScene(sceneToLoad));
        }
    }
}
