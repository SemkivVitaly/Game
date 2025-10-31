using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

// It's highly recommended to use TextMeshPro for UI elements.
// using TMPro;

public class CharacterCreationUI : MonoBehaviour
{
    private const string DefaultCharacterName = "Player";

    [Header("UI Components")]
    [SerializeField, Tooltip("The main panel for the character creation UI.")]
    private GameObject characterCreationPanel;
    [SerializeField, Tooltip("Input field for the character's name.")]
    private InputField characterNameInput; // Consider using TMP_InputField
    [SerializeField, Tooltip("Slider to set the character's health attribute.")]
    private Slider healthSlider;
    [SerializeField, Tooltip("Slider to set the character's strength attribute.")]
    private Slider strengthSlider;
    [SerializeField, Tooltip("Slider to set the character's dexterity attribute.")]
    private Slider dexteritySlider;
    [SerializeField, Tooltip("Slider to set the character's intelligence attribute.")]
    private Slider intelligenceSlider;
    [SerializeField, Tooltip("Button to finalize character creation.")]
    private Button createCharacterButton;
    [SerializeField, Tooltip("Button to cancel character creation and close the panel.")]
    private Button cancelButton;

    [Header("Visual Customization")]
    [SerializeField, Tooltip("The renderer for the character model to apply materials to.")]
    private SkinnedMeshRenderer characterModel;
    [SerializeField, Tooltip("Available skin materials for the character.")]
    private Material[] skinMaterials;
    [SerializeField, Tooltip("Available hair models for the character.")]
    private GameObject[] hairModels;
    [SerializeField, Tooltip("Available clothing models for the character.")]
    private GameObject[] clothingModels;

    [Header("Attribute System")]
    [SerializeField, Tooltip("Total points available to distribute among attributes.")]
    private int totalAttributePoints = 20;

    private int _selectedSkinIndex = 0;
    private int _selectedHairIndex = 0;
    private int _selectedClothingIndex = 0;

    private List<Slider> _attributeSliders;
    private bool _isAdjustingSliders = false; // Prevents recursive adjustments

    private void Awake()
    {
        // It's good practice to cache components and validate references in Awake.
        if (characterCreationPanel == null) Debug.LogError("Character Creation Panel is not assigned.");
        if (createCharacterButton == null) Debug.LogError("Create Character Button is not assigned.");

        _attributeSliders = new List<Slider> { healthSlider, strengthSlider, dexteritySlider, intelligenceSlider };
        _attributeSliders.RemoveAll(item => item == null); // Remove any unassigned sliders
    }

    private void OnEnable()
    {
        // Add listeners when the object is enabled
        createCharacterButton?.onClick.AddListener(OnCreateCharacterClicked);
        cancelButton?.onClick.AddListener(OnCancelClicked);
        foreach (var slider in _attributeSliders)
        {
            slider.onValueChanged.AddListener(OnAttributeSliderChanged);
        }
    }

    private void OnDisable()
    {
        // It's crucial to remove listeners to prevent memory leaks and errors.
        createCharacterButton?.onClick.RemoveListener(OnCreateCharacterClicked);
        cancelButton?.onClick.RemoveListener(OnCancelClicked);
        foreach (var slider in _attributeSliders)
        {
            slider.onValueChanged.RemoveListener(OnAttributeSliderChanged);
        }
    }

    private void Start()
    {
        InitializeUI();
    }

    private void InitializeUI()
    {
        // Set initial visual state
        UpdateVisualOption(hairModels, ref _selectedHairIndex, 0);
        UpdateVisualOption(clothingModels, ref _selectedClothingIndex, 0);
        UpdateSkin(0);

        // Initially hide the panel
        characterCreationPanel?.SetActive(false);
    }

    private void OnAttributeSliderChanged(float value)
    {
        if (_isAdjustingSliders) return;

        _isAdjustingSliders = true;
        DistributeAttributePoints();
        _isAdjustingSliders = false;
    }

    private void DistributeAttributePoints()
    {
        float currentTotal = _attributeSliders.Sum(s => s.value);

        if (currentTotal > totalAttributePoints)
        {
            float excess = currentTotal - totalAttributePoints;
            // Reduce other sliders proportionally to the excess
            var otherSliders = _attributeSliders.Where(s => s.value > s.minValue).ToList();
            float totalReducible = otherSliders.Sum(s => s.value - s.minValue);

            if (totalReducible > 0)
            {
                foreach (var slider in otherSliders)
                {
                    float reduction = excess * ((slider.value - slider.minValue) / totalReducible);
                    slider.value -= reduction;
                }
            }
        }
    }

    private void OnCreateCharacterClicked()
    {
        string characterName = characterNameInput.text;
        if (string.IsNullOrWhiteSpace(characterName))
        {
            characterName = DefaultCharacterName;
        }

        CreateCharacter(characterName);
    }

    private void OnCancelClicked()
    {
        HideCharacterCreation();
    }

    private void CreateCharacter(string name)
    {
        Debug.Log($"Creating character: {name} with Health: {healthSlider.value}, Strength: {strengthSlider.value}, etc.");

        // Here you would gather all data (name, stats, appearance indices)
        // into a data object and pass it to a game manager or save system.
        // e.g., GameManager.Instance.FinalizeCharacter(characterData);

        HideCharacterCreation();
    }

    public void ChangeSkin(int direction)
    {
        UpdateSkin(direction);
    }

    private void UpdateSkin(int direction)
    {
        if (characterModel == null || skinMaterials == null || skinMaterials.Length == 0) return;

        _selectedSkinIndex = (_selectedSkinIndex + direction + skinMaterials.Length) % skinMaterials.Length;
        
        // Using .material creates an instance. This is correct for unique customization.
        // Be aware of memory implications. Use .sharedMaterial if the change
        // should affect all renderers using this material asset.
        characterModel.material = skinMaterials[_selectedSkinIndex];
    }

    public void ChangeHair(int direction)
    {
        UpdateVisualOption(hairModels, ref _selectedHairIndex, direction);
    }

    public void ChangeClothing(int direction)
    {
        UpdateVisualOption(clothingModels, ref _selectedClothingIndex, direction);
    }

    private void UpdateVisualOption(GameObject[] options, ref int currentIndex, int direction)
    {
        if (options == null || options.Length == 0) return;

        // Deactivate current option if it's valid
        if (currentIndex >= 0 && currentIndex < options.Length && options[currentIndex] != null)
        {
            options[currentIndex].SetActive(false);
        }

        // Calculate new index with wrap-around
        currentIndex = (currentIndex + direction + options.Length) % options.Length;

        // Activate new option if it's valid
        if (currentIndex >= 0 && currentIndex < options.Length && options[currentIndex] != null)
        {
            options[currentIndex].SetActive(true);
        }
    }

    public void ShowCharacterCreation()
    {
        characterCreationPanel?.SetActive(true);
        // Optionally reset UI to default state here
    }

    public void HideCharacterCreation()
    {
        characterCreationPanel?.SetActive(false);
    }
}