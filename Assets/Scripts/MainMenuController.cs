
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour
{
    private UIDocument uiDocument;

    private VisualElement mainMenu;
    private VisualElement settingsMenu;

    private Button playButton;
    private Button settingsButton;
    private Button backButton;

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
            UnityEngine.Debug.LogError(
                "Main Menu UIDocument is missing!"
            );
            return;
        }

        VisualElement root =
            uiDocument.rootVisualElement;

        mainMenu = root.Q<VisualElement>("main-menu");
        settingsMenu = root.Q<VisualElement>("settings-menu");

        playButton = root.Q<Button>("play-button");
        settingsButton = root.Q<Button>("settings-button");
        backButton = root.Q<Button>("back-button");

        musicSlider = root.Q<Slider>("music-slider");
        soundSlider = root.Q<Slider>("sound-slider");

        if (mainMenu == null ||
            settingsMenu == null ||
            playButton == null ||
            settingsButton == null ||
            backButton == null ||
            musicSlider == null ||
            soundSlider == null)
        {
            UnityEngine.Debug.LogError(
                "One or more Main Menu UI elements are missing. Check their UXML names!"
            );
            return;
        }

        // Connect buttons.
        playButton.clicked += OnPlayClicked;
        settingsButton.clicked += OnSettingsClicked;
        backButton.clicked += OnBackClicked;

        // Connect volume sliders.
        musicSlider.RegisterValueChangedCallback(
            OnMusicVolumeChanged
        );

        soundSlider.RegisterValueChangedCallback(
            OnSoundVolumeChanged
        );

        // Load saved-in-memory volume settings.
        if (SoundManager.Instance != null)
        {
            musicSlider.SetValueWithoutNotify(
                SoundManager.Instance.MusicVolume
            );

            soundSlider.SetValueWithoutNotify(
                SoundManager.Instance.SoundVolume
            );
        }

        ShowMainMenu();

        UnityEngine.Debug.Log(
            "Main Menu initialized!"
        );
    }

    private void OnPlayClicked()
    {
        UnityEngine.Debug.Log(
            "Loading game scene..."
        );

        SceneManager.LoadScene("MainScene");
    }

    private void OnSettingsClicked()
    {
        ShowSettings();
    }

    private void OnBackClicked()
    {
        ShowMainMenu();
    }

    private void ShowMainMenu()
    {
        mainMenu.style.display = DisplayStyle.Flex;
        settingsMenu.style.display = DisplayStyle.None;
    }

    private void ShowSettings()
    {
        mainMenu.style.display = DisplayStyle.None;
        settingsMenu.style.display = DisplayStyle.Flex;
    }

    private void OnMusicVolumeChanged(
        ChangeEvent<float> evt)
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetMusicVolume(
                evt.newValue
            );
        }
    }

    private void OnSoundVolumeChanged(
        ChangeEvent<float> evt)
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetSoundVolume(
                evt.newValue
            );
        }
    }

    private void OnDestroy()
    {
        if (playButton != null)
            playButton.clicked -= OnPlayClicked;

        if (settingsButton != null)
            settingsButton.clicked -= OnSettingsClicked;

        if (backButton != null)
            backButton.clicked -= OnBackClicked;

        if (musicSlider != null)
            musicSlider.UnregisterValueChangedCallback(
                OnMusicVolumeChanged
            );

        if (soundSlider != null)
            soundSlider.UnregisterValueChangedCallback(
                OnSoundVolumeChanged
            );
    }
}
