

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour
{
    public static bool PlayAgainstBot = false;

    private UIDocument uiDocument;

    private VisualElement mainMenu;
    private VisualElement settingsMenu;
    private VisualElement gameModeMenu;

    private Button playButton;
    private Button settingsButton;
    private Button backButton;

    private Button playerVsPlayerButton;
    private Button playerVsBotButton;
    private Button modeBackButton;

    private Slider musicSlider;
    private Slider soundSlider;

    private void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
    }

    private void Start()
    {
        SetupUI();
    }

    private void SetupUI()
    {
        if (uiDocument == null)
        {
            Debug.LogError("Main Menu UIDocument is missing!");
            return;
        }

        VisualElement root = uiDocument.rootVisualElement;

        mainMenu = root.Q<VisualElement>("main-menu");
        settingsMenu = root.Q<VisualElement>("settings-menu");
        gameModeMenu = root.Q<VisualElement>("game-mode-menu");

        playButton = root.Q<Button>("play-button");
        settingsButton = root.Q<Button>("settings-button");
        backButton = root.Q<Button>("back-button");

        playerVsPlayerButton = root.Q<Button>("pvp-button");
        playerVsBotButton = root.Q<Button>("bot-button");
        modeBackButton = root.Q<Button>("mode-back-button");

        musicSlider = root.Q<Slider>("music-slider");
        soundSlider = root.Q<Slider>("sound-slider");

        if (mainMenu == null || settingsMenu == null ||
            gameModeMenu == null || playButton == null ||
            settingsButton == null || backButton == null ||
            playerVsPlayerButton == null ||
            playerVsBotButton == null ||
            modeBackButton == null ||
            musicSlider == null || soundSlider == null)
        {
            Debug.LogError("One or more Main Menu UI elements are missing!");
            return;
        }

        playButton.clicked += OnPlayClicked;
        settingsButton.clicked += OnSettingsClicked;
        backButton.clicked += OnBackClicked;

        playerVsPlayerButton.clicked += OnPlayerVsPlayerClicked;
        playerVsBotButton.clicked += OnPlayerVsBotClicked;
        modeBackButton.clicked += OnModeBackClicked;

        musicSlider.RegisterValueChangedCallback(OnMusicVolumeChanged);
        soundSlider.RegisterValueChangedCallback(OnSoundVolumeChanged);

        if (SoundManager.Instance != null)
        {
            musicSlider.SetValueWithoutNotify(
                SoundManager.Instance.MusicVolume);

            soundSlider.SetValueWithoutNotify(
                SoundManager.Instance.SoundVolume);
        }

        ShowMainMenu();

        Debug.Log("Main Menu initialized!");
    }

    // OPEN GAME MODE SCREEN

    private void OnPlayClicked()
    {
        ShowGameModeMenu();
    }

    // PLAYER VS PLAYER

    private void OnPlayerVsPlayerClicked()
    {
        PlayAgainstBot = false;
        LoadGame();
    }

    // PLAYER VS BOT

    private void OnPlayerVsBotClicked()
    {
        PlayAgainstBot = true;
        LoadGame();
    }

    private void LoadGame()
    {
        Debug.Log(
            PlayAgainstBot
            ? "Starting Player vs Bot!"
            : "Starting Player vs Player!"
        );

        SceneManager.LoadScene("MainScene");
    }

    // SETTINGS

    private void OnSettingsClicked()
    {
        ShowSettings();
    }

    private void OnBackClicked()
    {
        ShowMainMenu();
    }

    // GAME MODE BACK

    private void OnModeBackClicked()
    {
        ShowMainMenu();
    }

    // SCREEN MANAGEMENT

    private void ShowMainMenu()
    {
        mainMenu.style.display = DisplayStyle.Flex;
        settingsMenu.style.display = DisplayStyle.None;
        gameModeMenu.style.display = DisplayStyle.None;
    }

    private void ShowSettings()
    {
        mainMenu.style.display = DisplayStyle.None;
        settingsMenu.style.display = DisplayStyle.Flex;
        gameModeMenu.style.display = DisplayStyle.None;
    }

    private void ShowGameModeMenu()
    {
        mainMenu.style.display = DisplayStyle.None;
        settingsMenu.style.display = DisplayStyle.None;
        gameModeMenu.style.display = DisplayStyle.Flex;
    }

    // VOLUME SETTINGS

    private void OnMusicVolumeChanged(ChangeEvent<float> evt)
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.SetMusicVolume(evt.newValue);
    }

    private void OnSoundVolumeChanged(ChangeEvent<float> evt)
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.SetSoundVolume(evt.newValue);
    }

    private void OnDestroy()
    {
        if (playButton != null)
            playButton.clicked -= OnPlayClicked;

        if (settingsButton != null)
            settingsButton.clicked -= OnSettingsClicked;

        if (backButton != null)
            backButton.clicked -= OnBackClicked;

        if (playerVsPlayerButton != null)
            playerVsPlayerButton.clicked -= OnPlayerVsPlayerClicked;

        if (playerVsBotButton != null)
            playerVsBotButton.clicked -= OnPlayerVsBotClicked;

        if (modeBackButton != null)
            modeBackButton.clicked -= OnModeBackClicked;

        if (musicSlider != null)
            musicSlider.UnregisterValueChangedCallback(OnMusicVolumeChanged);

        if (soundSlider != null)
            soundSlider.UnregisterValueChangedCallback(OnSoundVolumeChanged);
    }
}
