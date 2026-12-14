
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

    private Color redColor = Color.red;
    private Color yellowColor = Color.yellow;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);

            Collider2D hit = Physics2D.OverlapPoint(worldPosition);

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
            else
            {
                UnityEngine.Debug.Log("No slot detected!");
            }
        }
    }

    public void DropDisc(int column)
    {
        // Find the lowest empty row.
        for (int row = 0; row < Rows; row++)
        {
            if (board[column, row] == 0)
            {
                // Store the player in the board array.
                board[column, row] = currentPlayer;

                // Create the visual disc.
                CreateDisc(column, row);

                UnityEngine.Debug.Log(
                    "Player " + currentPlayer +
                    " dropped a disc in column " + column
                );

                // Switch players.
                currentPlayer = currentPlayer == 1 ? 2 : 1;

                return;
            }
        }

        UnityEngine.Debug.Log("This column is full!");
    }

    private void CreateDisc(int column, int row)
    {
        GameObject disc = new GameObject("Disc_" + column + "_" + row);

        SpriteRenderer renderer = disc.AddComponent<SpriteRenderer>();

        renderer.sprite = BoardSetup.Instance.CircleSprite;

        renderer.color = currentPlayer == 1
            ? redColor
            : yellowColor;

        disc.transform.position = BoardSetup.Instance.GetCellPosition(column, row);

        disc.transform.localScale = new Vector3(0.85f, 0.85f, 1);

        discs[column, row] = disc;
    }
}
