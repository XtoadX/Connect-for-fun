
using System.Diagnostics;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private const int Columns = 7;
    private const int Rows = 6;

    private int[,] board = new int[Columns, Rows];

    private GameObject[,] discs = new GameObject[Columns, Rows];

    private int currentPlayer = 1;

    private bool gameOver = false;

    private Color redColor = Color.red;
    private Color yellowColor = Color.yellow;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        // Don't accept input if the game is over.
        if (gameOver)
            return;

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition =
                Mouse.current.position.ReadValue();

            Vector3 worldPosition =
                Camera.main.ScreenToWorldPoint(mousePosition);

            Collider2D hit =
                Physics2D.OverlapPoint(worldPosition);

            if (hit != null)
            {
                SlotClickHandler slot =
                    hit.GetComponent<SlotClickHandler>();

                if (slot != null)
                {
                    UnityEngine.Debug.Log("Clicked column: " + slot.column);

                    DropDisc(slot.column);
                }
            }
        }
    }

    public void DropDisc(int column)
    {
        // Check whether the game has ended.
        if (gameOver)
            return;

        // Check that the column is valid.
        if (column < 0 || column >= Columns)
            return;

        // Find the lowest empty row.
        for (int row = 0; row < Rows; row++)
        {
            if (board[column, row] == 0)
            {
                // Store the current player in the board.
                board[column, row] = currentPlayer;

                // Create the visual disc.
                CreateDisc(column, row);

                UnityEngine.Debug.Log(
                    "Player " + currentPlayer +
                    " dropped a disc in column " + column
                );

                // Check if the player has won.
                if (CheckWin(column, row))
                {
                    gameOver = true;

                    UnityEngine.Debug.Log(
                        "PLAYER " + currentPlayer + " WINS!"
                    );

                    return;
                }

                // Check if the board is full.
                if (CheckDraw())
                {
                    gameOver = true;

                    UnityEngine.Debug.Log("IT'S A DRAW!");

                    return;
                }

                // Switch players.
                currentPlayer = currentPlayer == 1 ? 2 : 1;

                UnityEngine.Debug.Log(
                    "Player " + currentPlayer + "'s turn!"
                );

                return;
            }
        }

        UnityEngine.Debug.Log("This column is full!");
    }

    private void CreateDisc(int column, int row)
    {
        GameObject disc = new GameObject(
            "Disc_" + column + "_" + row
        );

        SpriteRenderer renderer =
            disc.AddComponent<SpriteRenderer>();

        renderer.sprite = BoardSetup.Instance.CircleSprite;

        renderer.color = currentPlayer == 1
            ? redColor
            : yellowColor;

        disc.transform.position =
            BoardSetup.Instance.GetCellPosition(column, row);

        disc.transform.localScale =
            new Vector3(0.85f, 0.85f, 1);

        discs[column, row] = disc;
    }

    // WIN DETECTION

    private bool CheckWin(int column, int row)
    {
        int player = board[column, row];

        // Horizontal.
        if (CountDirection(column, row, 1, 0, player) >= 4)
            return true;

        // Vertical.
        if (CountDirection(column, row, 0, 1, player) >= 4)
            return true;

        // Diagonal (/).
        if (CountDirection(column, row, 1, 1, player) >= 4)
            return true;

        // Diagonal (\).
        if (CountDirection(column, row, 1, -1, player) >= 4)
            return true;

        return false;
    }

    private int CountDirection(
        int column,
        int row,
        int dx,
        int dy,
        int player)
    {
        int count = 1;

        // Count matching discs in one direction.
        count += CountConnected(
            column, row, dx, dy, player
        );

        // Count matching discs in the opposite direction.
        count += CountConnected(
            column, row, -dx, -dy, player
        );

        return count;
    }

    private int CountConnected(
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
            board[x, y] == player
        )
        {
            count++;

            x += dx;
            y += dy;
        }

        return count;
    }

    // DRAW DETECTION

    private bool CheckDraw()
    {
        for (int column = 0; column < Columns; column++)
        {
            for (int row = 0; row < Rows; row++)
            {
                if (board[column, row] == 0)
                    return false;
            }
        }

        return true;
    }
}
