
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ConnectFourFunUi : MonoBehaviour
{
    private UIDocument uiDocument;

    private Label turnLabel;
    private Button restartButton;

    private bool buttonConnected = false;

    private void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
    }

    private void Start()
    {
        EnsureUIReady();
    }

    private void EnsureUIReady()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        if (uiDocument == null)
        {
            UnityEngine.Debug.LogError(
                "UI Document is missing!"
            );
            return;
        }

        VisualElement root =
            uiDocument.rootVisualElement;

        if (root == null)
            return;

        if (turnLabel == null)
            turnLabel = root.Q<Label>("turn-label");

        if (restartButton == null)
            restartButton = root.Q<Button>("restart-button");

        if (turnLabel == null)
        {
            UnityEngine.Debug.LogError(
                "Could not find turn-label in UXML!"
            );
        }

        if (restartButton == null)
        {
            UnityEngine.Debug.LogError(
                "Could not find restart-button in UXML!"
            );
        }

        if (restartButton != null && !buttonConnected)
        {
            restartButton.clicked += OnRestartClicked;

            restartButton.style.display =
                DisplayStyle.None;

            buttonConnected = true;
        }
    }

    // UPDATE PLAYER TURN

    public void UpdateTurn(int player)
    {
        EnsureUIReady();

        if (turnLabel == null)
            return;

        turnLabel.style.display = DisplayStyle.Flex;

        if (player == 1)
        {
            turnLabel.text = "RED PLAYER'S TURN";
            turnLabel.style.color = Color.red;
        }
        else
        {
            turnLabel.text = "YELLOW PLAYER'S TURN";
            turnLabel.style.color = Color.yellow;
        }

        // Hide restart button during gameplay.
        if (restartButton != null)
        {
            restartButton.style.display =
                DisplayStyle.None;
        }
    }

    // SHOW WINNER

    public void ShowWinner(int player)
    {
        EnsureUIReady();

        if (turnLabel == null)
            return;

        turnLabel.text = player == 1
            ? "RED PLAYER WINS!"
            : "YELLOW PLAYER WINS!";

        turnLabel.style.color = player == 1
            ? Color.red
            : Color.yellow;

        // Show restart button.
        if (restartButton != null)
        {
            restartButton.style.display =
                DisplayStyle.Flex;
        }
    }

    // SHOW DRAW

    public void ShowDraw()
    {
        EnsureUIReady();

        if (turnLabel == null)
            return;

        turnLabel.text = "IT'S A DRAW!";
        turnLabel.style.color = Color.white;

        // Show restart button.
        if (restartButton != null)
        {
            restartButton.style.display =
                DisplayStyle.Flex;
        }
    }

    // RESTART BUTTON

    private void OnRestartClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
        else
        {
            UnityEngine.Debug.LogError(
                "GameManager instance not found!"
            );
        }
    }

    private void OnDestroy()
    {
        if (restartButton != null && buttonConnected)
        {
            restartButton.clicked -= OnRestartClicked;
        }
    }
}
