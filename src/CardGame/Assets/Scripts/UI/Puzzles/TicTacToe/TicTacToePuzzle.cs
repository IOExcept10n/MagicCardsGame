using MIDIFrogs.CardGame.Assets.Scripts.World.Puzzles;
using MIDIFrogs.CardGame.Assets.Scripts.World.Puzzles.TicTacToe;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Puzzles.TicTacToe
{
    public class TicTacToePuzzle : MonoBehaviour, IPuzzle, ITicTacToePuzzle
    {
        private const int Empty = 0;
        private const int Player = 1;
        private const int Ai = 2;

        private static readonly int[][] Lines =
        {
            new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 6, 7, 8 },
            new[] { 0, 3, 6 }, new[] { 1, 4, 7 }, new[] { 2, 5, 8 },
            new[] { 0, 4, 8 }, new[] { 2, 4, 6 },
        };

        [SerializeField] private Button[] cells;
        [SerializeField] private TMP_Text[] cellLabels;
        [SerializeField] private TMP_Text status;
        [SerializeField] private string playerMark = "X";
        [SerializeField] private string aiMark = "O";

        private readonly int[] board = new int[9];
        private int aiLookahead;
        private bool finished;

        public event Action OnSucceeded;
        public event Action OnFailed;

        public void Configure(int lookahead)
        {
            aiLookahead = Mathf.Clamp(lookahead, 0, 1);
        }

        public void Begin()
        {
            ResetBoard();
            for (int i = 0; i < cells.Length; i++)
            {
                int captured = i;
                cells[i].onClick.RemoveAllListeners();
                cells[i].onClick.AddListener(() => OnCellClicked(captured));
            }
            if (status != null) status.text = string.Empty;
        }

        public void Cancel()
        {
            if (finished) return;
            finished = true;
            OnFailed?.Invoke();
            Destroy(gameObject);
        }

        private void ResetBoard()
        {
            for (int i = 0; i < board.Length; i++) board[i] = Empty;
            if (cellLabels != null)
                for (int i = 0; i < cellLabels.Length; i++)
                    if (cellLabels[i] != null) cellLabels[i].text = string.Empty;
            for (int i = 0; i < cells.Length; i++)
                if (cells[i] != null) cells[i].interactable = true;
            finished = false;
        }

        private void OnCellClicked(int index)
        {
            if (finished || board[index] != Empty) return;

            Place(index, Player);

            if (CheckWin(Player)) { Finish(true); return; }
            if (IsFull()) { Finish(false); return; }

            int aiMove = ChooseAiMove();
            if (aiMove < 0) { Finish(false); return; }

            Place(aiMove, Ai);

            if (CheckWin(Ai)) { Finish(false); return; }
            if (IsFull()) { Finish(false); return; }
        }

        private void Place(int index, int who)
        {
            board[index] = who;
            if (cellLabels != null && index < cellLabels.Length && cellLabels[index] != null)
                cellLabels[index].text = who == Player ? playerMark : aiMark;
            if (cells[index] != null) cells[index].interactable = false;
        }

        private void Finish(bool success)
        {
            finished = true;
            for (int i = 0; i < cells.Length; i++)
                if (cells[i] != null) cells[i].interactable = false;

            if (status != null) status.text = success ? "You win!" : "You lose.";

            if (success) OnSucceeded?.Invoke();
            else OnFailed?.Invoke();

            Destroy(gameObject, 0.6f);
        }

        private int ChooseAiMove()
        {
            if (aiLookahead >= 1)
            {
                int win = FindWinningMove(Ai);
                if (win >= 0) return win;
                int block = FindWinningMove(Player);
                if (block >= 0) return block;
                if (board[4] == Empty) return 4;
            }

            var emptyIndices = new List<int>();
            for (int i = 0; i < board.Length; i++)
                if (board[i] == Empty) emptyIndices.Add(i);
            if (emptyIndices.Count == 0) return -1;
            return emptyIndices[UnityEngine.Random.Range(0, emptyIndices.Count)];
        }

        private int FindWinningMove(int who)
        {
            foreach (var line in Lines)
            {
                int empty = -1;
                int count = 0;
                foreach (var idx in line)
                {
                    if (board[idx] == who) count++;
                    else if (board[idx] == Empty) empty = idx;
                    else { empty = -2; break; }
                }
                if (empty >= 0 && count == 2) return empty;
            }
            return -1;
        }

        private bool CheckWin(int who)
        {
            foreach (var line in Lines)
            {
                if (board[line[0]] == who && board[line[1]] == who && board[line[2]] == who)
                    return true;
            }
            return false;
        }

        private bool IsFull()
        {
            for (int i = 0; i < board.Length; i++)
                if (board[i] == Empty) return false;
            return true;
        }
    }
}
