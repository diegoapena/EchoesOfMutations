using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UIElements;

public class OptionsUI : MonoBehaviour
{
    public GameObject Options;

    private VisualElement menuButtons;
    private VisualElement optionsPanel;
    private Button optionsButton;
    private Button backButton;
    private Button spanishButton;
    private Button englishButton;
    private Button frenchButton;
    private Slider volumeSlider;

    public void Bind(VisualElement root, Button openButton)
    {
        menuButtons = root.Q("menu-buttons");
        optionsPanel = root.Q("options-panel");
        optionsButton = openButton;
        backButton = root.Q<Button>("back");
        spanishButton = root.Q<Button>("spanish");
        englishButton = root.Q<Button>("english");
        frenchButton = root.Q<Button>("french");
        volumeSlider = root.Q<Slider>("volume");

        backButton.clicked += ExitToOptions_Menu;
        spanishButton.clicked += SelectSpanish;
        englishButton.clicked += SelectEnglish;
        frenchButton.clicked += SelectFrench;
        volumeSlider.RegisterValueChangedCallback(SetVolume);
    }

    public void Unbind()
    {
        backButton.clicked -= ExitToOptions_Menu;
        spanishButton.clicked -= SelectSpanish;
        englishButton.clicked -= SelectEnglish;
        frenchButton.clicked -= SelectFrench;
        volumeSlider.UnregisterValueChangedCallback(SetVolume);
        optionsPanel.style.display = DisplayStyle.None;
        menuButtons.style.display = DisplayStyle.Flex;
        optionsPanel = null;
    }

    public void ExitToOptions_Menu()
    {
        if (optionsPanel != null)
        {
            optionsPanel.style.display = DisplayStyle.None;
            menuButtons.style.display = DisplayStyle.Flex;
            optionsButton.Focus();
            return;
        }

        Options.SetActive(false);
        Time.timeScale = 1f;
    }

    public void GoToOptions_Menu()
    {
        if (optionsPanel != null)
        {
            volumeSlider.SetValueWithoutNotify(AudioListener.volume);
            menuButtons.style.display = DisplayStyle.None;
            optionsPanel.style.display = DisplayStyle.Flex;
            backButton.Focus();
            return;
        }

        Options.SetActive(true);
        Time.timeScale = 0f;
    }

    private void SelectSpanish() => SelectLocale("es");
    private void SelectEnglish() => SelectLocale("en");
    private void SelectFrench() => SelectLocale("fr-FR");

    private void SelectLocale(string code)
    {
        var locale = LocalizationSettings.AvailableLocales.GetLocale(code);
        if (locale != null)
            LocalizationSettings.SelectedLocale = locale;
    }

    private void SetVolume(ChangeEvent<float> evt)
    {
        AudioListener.volume = evt.newValue;
    }
}

