using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Puzzles
{
    public abstract class PuzzleConfig : ScriptableObject
    {
        [SerializeField] protected GameObject prefab;

        public abstract IPuzzle CreateInstance(Transform parent);
    }
}
