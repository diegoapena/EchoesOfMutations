using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private UIDocument menuDocument;
    public OptionsUI optionsUI;
    public GameUI gameUI;
    public StatsUI statsUI;

    private Button playButton;
    private Button optionsButton;
    private Button exitButton;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        if (menuDocument == null)
            return;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        var root = menuDocument.rootVisualElement;
        playButton = root.Q<Button>("play");
        optionsButton = root.Q<Button>("options");
        exitButton = root.Q<Button>("exit");

        playButton.clicked += Jugar;
        exitButton.clicked += Exit;
        optionsButton.clicked += optionsUI.GoToOptions_Menu;
        optionsUI.Bind(root, optionsButton);
        playButton.Focus();
    }

    private void OnDisable()
    {
        if (playButton == null)
            return;

        playButton.clicked -= Jugar;
        exitButton.clicked -= Exit;
        optionsButton.clicked -= optionsUI.GoToOptions_Menu;
        optionsUI.Unbind();
        playButton = null;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void Jugar()
    {
        SceneManager.LoadScene("PrincipalCinematic");
    }
    public void Exit()
    {
        Application.Quit();

    }
    public void GoToEntities()
    {
        SceneManager.LoadScene("");
    }

}
