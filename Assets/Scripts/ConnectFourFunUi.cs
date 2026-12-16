
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ConnectFourFunUi : MonoBehaviour
{
    private UIDocument uiDocument;

    private Label turnLabel;
    private Button restartButton;

    private void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
    }

    private void Start()
    {
        VisualElement root = uiDocument.rootVisualElement;

        turnLabel = root.Q<Label>("turn-label");
        restartButton = root.Q<Button>("restart-button");

        if (turnLabel == null || restartButton == null)
        {
            UnityEngine.Debug.LogError("UI elements could not be found!");
            return;
        }

        restartButton.clicked += OnRestartClicked;

        // Hide restart button at the beginning.
        restartButton.style.display = DisplayStyle.None;
    }

    public void UpdateTurn(int player)
    {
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

        // Hide restart button while playing.
        restartButton.style.display = DisplayStyle.None;
    }

    public void ShowWinner(int player)
    {
        turnLabel.text = player == 1
            ? "RED PLAYER WINS!"
            : "YELLOW PLAYER WINS!";

        turnLabel.style.color = player == 1
            ? Color.red
            : Color.yellow;

        // Show restart button after winning.
        restartButton.style.display = DisplayStyle.Flex;
    }

    public void ShowDraw()
    {
        turnLabel.text = "IT'S A DRAW!";
        turnLabel.style.color = Color.white;

        // Show restart button after a draw.
        restartButton.style.display = DisplayStyle.Flex;
    }

    private void OnRestartClicked()
    {
        GameManager.Instance.RestartGame();
    }

    private void OnDestroy()
    {
        if (restartButton != null)
            restartButton.clicked -= OnRestartClicked;
    }
}
