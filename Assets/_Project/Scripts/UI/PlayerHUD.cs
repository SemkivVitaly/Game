using UnityEngine;
using TMPro;
using UnityEngine.UI;

// Отображает информацию о состоянии локального игрока (здоровье, нужды и т.д.)
public class PlayerHUD : MonoBehaviour
{
    public TextMeshProUGUI healthText;
    public Slider hungerSlider;
    public Slider thirstSlider;

    private CharacterStats _localPlayerStats;

    void Update()
    {
        if (_localPlayerStats == null)
        {
            if (Player.LocalInstance != null)
            {
                _localPlayerStats = Player.LocalInstance.Stats;
                SubscribeToStatChanges();
            }
        }
    }

    void OnDestroy()
    {
        UnsubscribeFromStatChanges();
    }

    private void SubscribeToStatChanges()
    {
        if (_localPlayerStats == null) return;
        
        _localPlayerStats.Health.OnValueChanged += UpdateHealthUI;
        _localPlayerStats.Hunger.OnValueChanged += UpdateHungerUI;
        _localPlayerStats.Thirst.OnValueChanged += UpdateThirstUI;

        // Update UI with initial values
        UpdateHealthUI(0, _localPlayerStats.Health.Value);
        UpdateHungerUI(0, _localPlayerStats.Hunger.Value);
        UpdateThirstUI(0, _localPlayerStats.Thirst.Value);
    }

    private void UnsubscribeFromStatChanges()
    {
        if (_localPlayerStats == null) return;
        _localPlayerStats.Health.OnValueChanged -= UpdateHealthUI;
        _localPlayerStats.Hunger.OnValueChanged -= UpdateHungerUI;
        _localPlayerStats.Thirst.OnValueChanged -= UpdateThirstUI;
    }

    private void UpdateHealthUI(int prev, int current)
    {
        healthText.text = $"Здоровье: {current} / {_localPlayerStats.MaxHealth.Value}";
    }

    private void UpdateHungerUI(int prev, int current)
    {
        hungerSlider.value = (float)current / 100f;
    }

    private void UpdateThirstUI(int prev, int current)
    {
        thirstSlider.value = (float)current / 100f;
    }
}