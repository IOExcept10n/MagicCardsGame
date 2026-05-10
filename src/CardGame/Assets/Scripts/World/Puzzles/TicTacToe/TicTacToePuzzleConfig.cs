using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Puzzles.TicTacToe
{
    [CreateAssetMenu(menuName = "Puzzles/Tic Tac Toe")]
    public class TicTacToePuzzleConfig : PuzzleConfig
    {
        [Tooltip("0 = random, 1 = blocks immediate threats and takes immediate wins.")]
        [Range(0, 1)]
        [SerializeField]
        private int aiLookahead = 1;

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
            if (puzzle is ITicTacToePuzzle configurable)
                configurable.Configure(aiLookahead);
            return puzzle;
        }
    }
}
