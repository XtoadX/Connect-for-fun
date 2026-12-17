
using System.Reflection.Emit;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ConnectFourFunUi : MonoBehaviour
{
    private UIDocument uiDocument;

    private UnityEngine.UIElements.Label turnLabel;
    private Button restartButton;
    private Button backButton;

    private bool buttonsConnected = false;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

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
            Debug.LogError("UI Document is missing!");
            return;
        }

        VisualElement root = uiDocument.rootVisualElement;

        if (root == null)
            return;

        if (turnLabel == null)
            turnLabel = root.Q<UnityEngine.UIElements.Label>("turn-label");

        if (restartButton == null)
            restartButton = root.Q<Button>("restart-button");

        if (backButton == null)
            backButton = root.Q<Button>("back-button");

        if (turnLabel == null)
            Debug.LogError("Could not find turn-label in UXML!");

        if (restartButton == null)
            Debug.LogError("Could not find restart-button in UXML!");

        if (backButton == null)
            Debug.LogError("Could not find back-button in UXML!");

        if (!buttonsConnected)
        {
            if (restartButton != null)
                restartButton.clicked += OnRestartClicked;

            if (backButton != null)
                backButton.clicked += OnBackClicked;

            buttonsConnected = true;
        }

        HideEndGameButtons();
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
            turnLabel.text = $"PLAYER {player}'S TURN";
            turnLabel.style.color = Color.red;
        }
        else
        {
            turnLabel.text = $"PLAYER {player}'S TURN";
            turnLabel.style.color = Color.yellow;
        }
        HideEndGameButtons();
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

        ShowEndGameButtons();
    }

    // SHOW DRAW

    public void ShowDraw()
    {
        EnsureUIReady();

        if (turnLabel == null)
            return;

        turnLabel.text = "IT'S A DRAW!";
        turnLabel.style.color = Color.white;

        ShowEndGameButtons();
    }

    // SHOW END GAME BUTTONS

    private void ShowEndGameButtons()
    {
        if (restartButton != null)
            restartButton.style.display = DisplayStyle.Flex;

        if (backButton != null)
            backButton.style.display = DisplayStyle.Flex;
    }

    // HIDE END GAME BUTTONS

    private void HideEndGameButtons()
    {
        if (restartButton != null)
            restartButton.style.display = DisplayStyle.None;

        if (backButton != null)
            backButton.style.display = DisplayStyle.None;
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
            Debug.LogError("GameManager instance not found!");
        }
    }

    // BACK TO MAIN MENU BUTTON

    private void OnBackClicked()
    {
        Debug.Log("Returning to Main Menu...");

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnDestroy()
    {
        if (restartButton != null)
            restartButton.clicked -= OnRestartClicked;

        if (backButton != null)
            backButton.clicked -= OnBackClicked;
    }
}
