using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject gameOverPanel;
    public Text gameOverTitleText;
    public Text gameOverMessageText;
    public Text statsText;
    public Button restartButton;
    public Button mainMenuButton;
    public Button quitButton;
    
    [Header("Game Stats")]
    public int daysSurvived = 0;
    public int itemsCrafted = 0;
    public int mealsCooked = 0;
    public int customersServed = 0;
    public float moneyEarned = 0f;
    
    [Header("References")]
    public GameManager gameManager;
    
    private void Start()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        
        InitializeUI();
    }
    
    private void InitializeUI()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);
        
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
    }
    
    public void ShowGameOver(string title, string message)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        if (gameOverTitleText != null)
        {
            gameOverTitleText.text = title;
        }
        
        if (gameOverMessageText != null)
        {
            gameOverMessageText.text = message;
        }
        
        UpdateStatsDisplay();
    }
    
    public void HideGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }
    
    private void UpdateStatsDisplay()
    {
        if (statsText != null)
        {
            string stats = $"Дней выжили: {daysSurvived}\n" +
                          $"Предметов создано: {itemsCrafted}\n" +
                          $"Блюд приготовлено: {mealsCooked}\n" +
                          $"Клиентов обслужено: {customersServed}\n" +
                          $"Заработано денег: ${moneyEarned:F2}";
            
            statsText.text = stats;
        }
    }
    
    public void SetGameStats(int days, int crafted, int cooked, int customers, float money)
    {
        daysSurvived = days;
        itemsCrafted = crafted;
        mealsCooked = cooked;
        customersServed = customers;
        moneyEarned = money;
    }
    
    // Button actions
    public void RestartGame()
    {
        // Reload current scene
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
    
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    
    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    
    // Specific game over scenarios
    public void ShowPlayerDeath()
    {
        ShowGameOver("Игра окончена", "Вы не смогли выжить...");
    }
    
    public void ShowRestaurantFailure()
    {
        ShowGameOver("Ресторан закрыт", "Ваш ресторан потерпел крах...");
    }
    
    public void ShowVictory()
    {
        ShowGameOver("Победа!", "Вы успешно построили процветающий ресторан!");
    }
}