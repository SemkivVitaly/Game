using UnityEngine;
using UnityEngine.UI;
using TMPro; // 1. Use TextMeshPro for superior text rendering
using BumStorane.Player;

// This script assumes a CharacterStats component with NetworkVariable<float> for Health.

public class HealthBarUI : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image healthFillImage;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Visual Settings")]
    [SerializeField] private Color highHealthColor = Color.green;
    [SerializeField] private Color lowHealthColor = Color.red;

    private CharacterStats currentStats;
    private const float MAX_HEALTH = 100f;

    private void OnDisable()
    {
        UnsubscribeFromEvents();
    }

    /// <summary>
    /// Initializes the health bar to track a specific CharacterStats instance.
    /// This decouples the UI from finding its own data source.
    /// </summary>
    /// <param name="statsToMonitor">The character stats to display.</param>
    public void Setup(CharacterStats statsToMonitor)
    {
        UnsubscribeFromEvents();

        currentStats = statsToMonitor;

        if (currentStats == null)
        {
            Debug.LogWarning("HealthBarUI.Setup was called with null stats. Hiding the UI.", this);
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);
        SubscribeToEvents();
        InitialUpdate();
    }

    private void SubscribeToEvents()
    {
        if (currentStats == null) return;
        
        currentStats.Health.OnValueChanged += OnHealthChanged;
    }

    private void UnsubscribeFromEvents()
    {
        if (currentStats != null)
        {
            currentStats.Health.OnValueChanged -= OnHealthChanged;
        }
    }

    private void InitialUpdate()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = MAX_HEALTH;
        }
        OnHealthChanged(0, currentStats.Health.Value);
    }

    private void OnHealthChanged(float previousValue, float newValue)
    {
        UpdateHealthDisplay();
    }

    private void UpdateHealthDisplay()
    {
        if (currentStats == null) return;

        float currentHealth = currentStats.Health.Value;

        float healthPercentage = (MAX_HEALTH > 0) ? currentHealth / MAX_HEALTH : 0f;

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (healthText != null)
        {
            healthText.text = $"{Mathf.RoundToInt(currentHealth)} / {Mathf.RoundToInt(MAX_HEALTH)}";
        }

        if (healthFillImage != null)
        {
            healthFillImage.color = Color.Lerp(lowHealthColor, highHealthColor, healthPercentage);
        }
    }
}
