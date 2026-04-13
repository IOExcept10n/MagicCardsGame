using MIDIFrogs.CardGame.Assets.Scripts.Cards.Data;
using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.World;
using UnityEngine;

namespace Assets.Scripts.HACK_TO_BE_REMOVED
{
    public class Bootstrap : MonoBehaviour
    {
        [Header("Database assets")]
        [SerializeField] private CardDatabaseAsset cardDatabase;
        [SerializeField] private SkillDatabaseAsset skillDatabase;
        [SerializeField] private EffectDatabaseAsset effectDatabase;

        [Header("Behavior")]
        [SerializeField] private SceneReference sceneToLoad;

        public void Awake()
        {
            var gameDatabase = new GameData(cardDatabase, skillDatabase, effectDatabase);
            CharacterFactory.Initialize(gameDatabase);
            DontDestroyOnLoad(gameObject);
            StartCoroutine(SceneNavigator.BeginLoadScene(sceneToLoad));
        }
    }
}
