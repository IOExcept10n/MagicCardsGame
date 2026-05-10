using System.Collections.Generic;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Puzzles.ConnectColors
{
    [CreateAssetMenu(menuName = "Puzzles/Connect Colors")]
    public class ConnectColorsPuzzleConfig : PuzzleConfig
    {
        [System.Serializable]
        public class Pair
        {
            public Color color = Color.white;
            public Vector2 a;
            public Vector2 b;
        }

        [SerializeField] private List<Pair> orderedPairs = new();
        [Min(0.01f)][SerializeField] private float touchTolerance = 24f;

        public IReadOnlyList<Pair> OrderedPairs => orderedPairs;
        public float TouchTolerance => touchTolerance;

        public override IPuzzle CreateInstance(Transform parent)
        {
            if (prefab == null) return null;

            var instance = Object.Instantiate(prefab, parent);
            var puzzle = instance.GetComponent<IPuzzle>();
            if (puzzle == null)
            {
                Object.Destroy(instance);
                return null;
            }
            if (puzzle is IConnectColorsPuzzle configurable)
                configurable.Configure(orderedPairs, touchTolerance);
            return puzzle;
        }
    }
}
