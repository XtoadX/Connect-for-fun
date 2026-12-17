
using UnityEngine;
using System.Collections.Generic;


public class ConnectFourBot : MonoBehaviour
{
    private const int Columns = 7;
    private const int Rows = 6;

    [Header("Bot Settings")]
    [SerializeField] private float thinkingTime = 1f;

    public float ThinkingTime => thinkingTime;

    // Find the best move for the bot.
    public int GetBestMove(int[,] board)
    {
        // Check if the bot can win.
        int winningMove = FindWinningMove(board, 2);

        if (winningMove != -1)
            return winningMove;

        // Check if the player needs to be blocked.
        int blockingMove = FindWinningMove(board, 1);

        if (blockingMove != -1)
            return blockingMove;

        //  Prefer the middle columns.
        int[] preferredColumns = { 3, 2, 4, 1, 5, 0, 6 };

        List<int> availableMoves = new List<int>();

        foreach (int column in preferredColumns)
        {
            if (board[column, Rows - 1] == 0)
                availableMoves.Add(column);
        }

        if (availableMoves.Count == 0)
            return -1;

        // Choose randomly from the preferred columns.
        return availableMoves[
            Random.Range(0, availableMoves.Count)
        ];
    }

    // Find a move that creates four connected discs.
    private int FindWinningMove(int[,] board, int player)
    {
        for (int column = 0; column < Columns; column++)
        {
            int row = GetAvailableRow(board, column);

            if (row == -1)
                continue;

            board[column, row] = player;

            bool wins = CheckWin(board, column, row, player);

            board[column, row] = 0;

            if (wins)
                return column;
        }

        return -1;
    }

    // Find the lowest empty row.
    private int GetAvailableRow(int[,] board, int column)
    {
        for (int row = 0; row < Rows; row++)
        {
            if (board[column, row] == 0)
                return row;
        }

        return -1;
    }

    // Check whether a move creates four connected discs.
    private bool CheckWin(
        int[,] board,
        int column,
        int row,
        int player)
    {
        return
            CountDirection(board, column, row, 1, 0, player) >= 4 ||
            CountDirection(board, column, row, 0, 1, player) >= 4 ||
            CountDirection(board, column, row, 1, 1, player) >= 4 ||
            CountDirection(board, column, row, 1, -1, player) >= 4;
    }

    private int CountDirection(
        int[,] board,
        int column,
        int row,
        int dx,
        int dy,
        int player)
    {
        return 1
            + CountConnected(board, column, row, dx, dy, player)
            + CountConnected(board, column, row, -dx, -dy, player);
    }

    private int CountConnected(
        int[,] board,
        int column,
        int row,
        int dx,
        int dy,
        int player)
    {
        int count = 0;

        int x = column + dx;
        int y = row + dy;

        while (
            x >= 0 && x < Columns &&
            y >= 0 && y < Rows &&
            board[x, y] == player)
        {
            count++;
            x += dx;
            y += dy;
        }

        return count;
    }
}
