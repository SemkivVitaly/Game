using UnityEngine;
using UnityEngine.SceneManagement;

// Управляет логикой главного меню.
public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager Instance { get; private set; }
    
    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject characterCreationPanel;
    [SerializeField] private GameObject settingsPanel;
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    private void Start()
    {
        // Show main menu by default
        ShowMainMenu();
    }
    
    public void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (characterCreationPanel != null) characterCreationPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }
    
    public void ShowCharacterCreation()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (characterCreationPanel != null) characterCreationPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }
    
    public void ShowSettings()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (characterCreationPanel != null) characterCreationPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void OnHostGameClicked()
    {
        // Переход в сцену лобби с намерением создания сервера
        PlayerPrefs.SetString("LobbyAction", "Host");
        PlayerPrefs.Save();
        SceneManager.LoadScene("02_Lobby");
    }

    public void OnFindGameClicked()
    {
        // Переход в сцену лобби с намерением поиска серверов
        PlayerPrefs.SetString("LobbyAction", "Find");
        PlayerPrefs.Save();
        SceneManager.LoadScene("02_Lobby");
    }

    public void OnSettingsClicked()
    {
        // Открыть меню настроек
        ShowSettings();
    }
    
    public void OnCharacterCreationClicked()
    {
        // Открыть меню создания персонажа
        ShowCharacterCreation();
    }
    
    public void OnBackFromCharacterCreationClicked()
    {
        // Вернуться в главное меню
        ShowMainMenu();
    }
    
    public void OnBackFromSettingsClicked()
    {
        // Вернуться в главное меню
        ShowMainMenu();
    }

    public void OnQuitClicked()
    {
        Application.Quit();
    }
}