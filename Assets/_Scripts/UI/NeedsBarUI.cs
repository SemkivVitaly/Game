using UnityEngine;
using UnityEngine.UI;
using TMPro; // 1. Use TextMeshPro for better performance and quality.
using System.Collections.Generic;
using System;
using BumStorane.Player;
using Unity.Netcode;

public class NeedsBarUI : MonoBehaviour
{
    // 2. Use an enum for type-safe identification of needs.
    public enum NeedType
    {
        Hunger,
        Thirst,
        Energy,
        Hygiene,
        Bladder,
        Bowels
    }

    [System.Serializable]
    public class NeedBar
    {
        [Tooltip("The slider component to represent the need value.")]
        public Slider slider;
        [Tooltip("The fill image of the slider, its color will be interpolated.")]
        public Image fillImage;
        [Tooltip("The TextMeshPro text to display the numeric value.")]
        public TextMeshProUGUI valueText;
        [Tooltip("The color when the need is high (e.g., full).")]
        public Color highColor = Color.green;
        [Tooltip("The color when the need is low (e.g., empty).")]
        public Color lowColor = Color.red;
    }

    // 3. A binding class to link a need type to its UI in the Inspector.
    [System.Serializable]
    public class NeedBarBinding
    {
        public NeedType type;
        public NeedBar bar;
    }

    [Header("UI Bindings")]
    // 4. Use a single list for all bindings. This is scalable and organized.
    [SerializeField]
    private List<NeedBarBinding> needBarBindings = new List<NeedBarBinding>();

    [Header("Dependencies")]
    [Tooltip("Reference to the character's stats component.")]
    // 5. Use a direct reference assigned in the Inspector instead of FindObjectOfType.
    [SerializeField]
    private CharacterStats characterStats;

    private readonly Dictionary<NetworkVariable<float>, Action<float, float>> _eventHandlers = new Dictionary<NetworkVariable<float>, Action<float, float>>();

    private void Awake()
    {
        // Fail-fast if dependencies are not set.
        if (characterStats == null)
        {   
            Debug.LogError($"{nameof(CharacterStats)} is not assigned in the Inspector on {gameObject.name}. Disabling component.", this);
            enabled = false;
        }
    }

    // 6. Use OnEnable/OnDisable to correctly handle subscribing and unsubscribing.
    private void OnEnable()
    {
        if (characterStats == null) return;

        foreach (var binding in needBarBindings)
        {
            NetworkVariable<float> statToBind = GetStatByType(binding.type);
            if (statToBind != null)
            {
                // Create a delegate that captures the necessary context for the update.
                Action<float, float> handler = (prev, current) => UpdateNeedBar(binding.bar, current, 100f);
                _eventHandlers[statToBind] = handler; // Store the delegate for unsubscribing.
                statToBind.OnValueChanged += handler; // Subscribe.

                // Perform an initial update to set the correct starting values.
                UpdateNeedBar(binding.bar, statToBind.Value, 100f);
            }
        }
    }

    private void OnDisable()
    {
        if (characterStats == null) return;

        // 7. Unsubscribe from all events to prevent memory leaks.
        foreach (var pair in _eventHandlers)
        {
            pair.Key.OnValueChanged -= pair.Value;
        }
        _eventHandlers.Clear();
    }

    private void UpdateNeedBar(NeedBar bar, float currentValue, float maxValue)
    {
        if (bar.slider == null) return;

        float percentage = (maxValue > 0) ? currentValue / maxValue : 0;
        bar.slider.value = percentage;

        // 8. Use TextMeshPro's SetText for efficient, garbage-free text updates.
        if (bar.valueText != null)
        {
            bar.valueText.SetText("{0:0}", currentValue);
        }

        if (bar.fillImage != null)
        {
            bar.fillImage.color = Color.Lerp(bar.lowColor, bar.highColor, percentage);
        }
    }

    // Helper method to get the correct Stat object based on the enum type.
    private NetworkVariable<float> GetStatByType(NeedType type)
    {
        switch (type)
        {
            case NeedType.Hunger: return characterStats.Hunger;
            case NeedType.Thirst: return characterStats.Thirst;
            case NeedType.Energy: return characterStats.Energy;
            case NeedType.Hygiene: return characterStats.Hygiene;
            case NeedType.Bladder: return characterStats.BladderNeed;
            case NeedType.Bowels: return characterStats.BowelsNeed;
            default:
                Debug.LogWarning($"No stat found for NeedType: {type}", this);
                return null;
        }
    }
}
