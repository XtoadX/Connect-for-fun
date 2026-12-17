
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public ConnectFourFunUi gameUI;

    private const int Columns = 7;
    private const int Rows = 6;

    private int[,] board = new int[Columns, Rows];

    private GameObject[,] discs = new GameObject[Columns, Rows];

    private int currentPlayer = 1;

    private bool gameOver = false;
    private bool isAnimating = false;

    [Header("Disc Animation")]
    [SerializeField] private float animationDuration = 0.4f;
    [SerializeField] private float dropStartHeight = 2f;
    [SerializeField] private float bounceHeight = 0.12f;

    [Header("Bot")]
    [SerializeField] private ConnectFourBot bot;
    private bool playAgainstBot = true;

    private Color redColor = Color.red;
    private Color yellowColor = Color.yellow;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        
        playAgainstBot = MainMenuController.PlayAgainstBot;

        if (gameUI != null)
        {
            
            gameUI.UpdateTurn(currentPlayer);
        }
        else
        {
            UnityEngine.Debug.LogError(
                "Game UI is not assigned in GameManager!"
            );
        }
    }

    private void Update()
    {
        // Don't accept input if the game is over or animating.
        if (gameOver || isAnimating)
            return;

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition =
                Mouse.current.position.ReadValue();

            if (Camera.main == null)
                return;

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
                    UnityEngine.Debug.Log(
                        "Clicked column: " + slot.column
                    );

                    DropDisc(slot.column);
                }
            }
        }
    }

    // DROP DISC

    public void DropDisc(int column)
    {
        if (gameOver || isAnimating)
            return;

        if (column < 0 || column >= Columns)
            return;

        // Find the lowest empty row.
        for (int row = 0; row < Rows; row++)
        {
            if (board[column, row] == 0)
            {
                // Reserve this board position.
                board[column, row] = currentPlayer;

                // Calculate the final disc position.
                Vector3 targetPosition =
                    BoardSetup.Instance.GetCellPosition(column, row);

                // Calculate the starting position above the board.
                Vector3 startPosition = targetPosition +
                    Vector3.up *
                    (dropStartHeight + (Rows - 1 - row) *
                    (BoardSetup.Instance.CellSize +
                    BoardSetup.Instance.Spacing));

                // Create the disc above the board.
                GameObject disc = CreateDisc(
                    column,
                    row,
                    startPosition
                );

                // Lock player input during animation.
                isAnimating = true;

                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.PlayDropSound();
                }

                UnityEngine.Debug.Log(
                    "Player " + currentPlayer +
                    " dropped a disc in column " + column
                );

                // Start the falling animation.
                StartCoroutine(
                    AnimateDisc(
                        disc,
                        startPosition,
                        targetPosition,
                        column,
                        row
                    )
                );

                return;
            }
        }

        UnityEngine.Debug.Log("This column is full!");
    }

    // CREATE DISC

    private GameObject CreateDisc(
        int column,
        int row,
        Vector3 startPosition)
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

        disc.transform.position = startPosition;

        disc.transform.localScale =
            new Vector3(0.85f, 0.85f, 1);

        discs[column, row] = disc;

        return disc;
    }

    private IEnumerator BotTurn()
    {
        isAnimating = true;

        yield return new WaitForSeconds(bot.ThinkingTime);

        if (gameOver)
        {
            isAnimating = false;
            yield break;
        }

        int column = bot.GetBestMove(board);

        isAnimating = false;

        if (column != -1)
        {
            DropDisc(column);
        }
    }

    // DISC FALL ANIMATION

    private IEnumerator AnimateDisc(
        GameObject disc,
        Vector3 startPosition,
        Vector3 targetPosition,
        int column,
        int row)
    {
        float fallDuration = animationDuration * 0.85f;
        float bounceDuration = animationDuration - fallDuration;

        // The disc falls slightly below its final position.
        Vector3 bounceTarget =
            targetPosition + Vector3.down * bounceHeight;

        float elapsedTime = 0f;

        // PHASE 1: Falling down.

        while (elapsedTime < fallDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsedTime / fallDuration
            );

            // Smooth ease-out movement.
            float easedT = 1f - Mathf.Pow(1f - t, 3f);

            disc.transform.position = Vector3.Lerp(
                startPosition,
                bounceTarget,
                easedT
            );

            yield return null;
        }

        // PHASE 2: Small bounce.

        elapsedTime = 0f;

        while (elapsedTime < bounceDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsedTime / bounceDuration
            );

            // Bounce upwards and settle into position.
            float bounceOffset =
                -bounceHeight *
                (1f - t) *
                Mathf.Cos(t * Mathf.PI * 2f);

            disc.transform.position =
                targetPosition + Vector3.up * bounceOffset;

            yield return null;
        }

        // Make sure the disc ends exactly in its slot.
        disc.transform.position = targetPosition;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayLandSound();
        }

        // Animation finished.
        isAnimating = false;

        UnityEngine.Debug.Log(
            "Disc animation finished!"
        );

        // Now check the game result.
        FinishMove(column, row);
    }

    // FINISH MOVE

    private void FinishMove(int column, int row)
    {
        // Check for a winner.
        if (CheckWin(column, row))
        {
            gameOver = true;

            if (gameUI != null)
                gameUI.ShowWinner(currentPlayer);

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayWinSound();
            }

            UnityEngine.Debug.Log(
                "PLAYER " + currentPlayer + " WINS!"
            );

            return;
        }

        // Check for a draw.
        if (CheckDraw())
        {
            gameOver = true;

            if (gameUI != null)
                gameUI.ShowDraw();

            UnityEngine.Debug.Log("IT'S A DRAW!");

            return;
        }

        // Switch players.
        currentPlayer = currentPlayer == 1 ? 2 : 1;

        if (gameUI != null)
            gameUI.UpdateTurn(currentPlayer);

        if (playAgainstBot && currentPlayer == 2)
        {
            StartCoroutine(BotTurn());
        }

        UnityEngine.Debug.Log(
            "Player " + currentPlayer + "'s turn!"
        );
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

        count += CountConnected(
            column, row, dx, dy, player
        );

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

    // RESTART GAME

    public void RestartGame()
    {
        // Stop any ongoing animation.
        StopAllCoroutines();

        isAnimating = false;
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayRestartSound();
        }
        // Destroy all existing discs.
        for (int column = 0; column < Columns; column++)
        {
            for (int row = 0; row < Rows; row++)
            {
                if (discs[column, row] != null)
                {
                    Destroy(discs[column, row]);
                    discs[column, row] = null;
                }

                // Clear board data.
                board[column, row] = 0;
            }
        }

        // Reset the player.
        currentPlayer = 1;

        // Allow playing again.
        gameOver = false;



        // Update the UI.
        if (gameUI != null)
            gameUI.UpdateTurn(currentPlayer);

        UnityEngine.Debug.Log(
            "Game restarted! Player 1's turn."
        );
    }
}
