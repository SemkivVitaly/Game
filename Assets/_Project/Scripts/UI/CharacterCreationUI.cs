using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Управляет UI меню создания персонажа
public class CharacterCreationUI : MonoBehaviour
{
    [Header("Character Preview")]
    [SerializeField] private GameObject maleCharacterPreview;
    [SerializeField] private GameObject femaleCharacterPreview;
    [SerializeField] private SkinnedMeshRenderer characterRenderer;
    
    [Header("Face Selection")]
    [SerializeField] private Button previousFaceButton;
    [SerializeField] private Button nextFaceButton;
    [SerializeField] private TextMeshProUGUI faceNameText;
    [SerializeField] private List<Material> faceMaterials = new List<Material>();
    
    [Header("Clothing Selection")]
    [SerializeField] private Button previousClothingButton;
    [SerializeField] private Button nextClothingButton;
    [SerializeField] private TextMeshProUGUI clothingNameText;
    [SerializeField] private List<Material> clothingMaterials = new List<Material>();
    
    [Header("Skin Color")]
    [SerializeField] private Button previousSkinColorButton;
    [SerializeField] private Button nextSkinColorButton;
    [SerializeField] private TextMeshProUGUI skinColorNameText;
    [SerializeField] private List<Color> skinColors = new List<Color>();
    
    [Header("Gender Selection")]
    [SerializeField] private Toggle maleToggle;
    [SerializeField] private Toggle femaleToggle;
    
    [Header("Randomization")]
    [SerializeField] private Button randomizeButton;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button backButton;
    
    // Current selections
    private int currentFaceIndex = 0;
    private int currentClothingIndex = 0;
    private int currentSkinColorIndex = 0;
    private bool isMale = true;
    
    private void Start()
    {
        SetupUI();
        UpdateCharacterPreview();
    }
    
    private void SetupUI()
    {
        // Setup face selection buttons
        if (previousFaceButton != null)
            previousFaceButton.onClick.AddListener(OnPreviousFaceClicked);
            
        if (nextFaceButton != null)
            nextFaceButton.onClick.AddListener(OnNextFaceClicked);
            
        // Setup clothing selection buttons
        if (previousClothingButton != null)
            previousClothingButton.onClick.AddListener(OnPreviousClothingClicked);
            
        if (nextClothingButton != null)
            nextClothingButton.onClick.AddListener(OnNextClothingClicked);
            
        // Setup skin color selection buttons
        if (previousSkinColorButton != null)
            previousSkinColorButton.onClick.AddListener(OnPreviousSkinColorClicked);
            
        if (nextSkinColorButton != null)
            nextSkinColorButton.onClick.AddListener(OnNextSkinColorClicked);
            
        // Setup gender toggles
        if (maleToggle != null)
        {
            maleToggle.onValueChanged.AddListener(OnMaleToggleChanged);
            maleToggle.isOn = true; // Male by default
        }
            
        if (femaleToggle != null)
            femaleToggle.onValueChanged.AddListener(OnFemaleToggleChanged);
            
        // Setup randomization and confirmation buttons
        if (randomizeButton != null)
            randomizeButton.onClick.AddListener(OnRandomizeClicked);
            
        if (confirmButton != null)
            confirmButton.onClick.AddListener(OnConfirmClicked);
            
        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);
            
        // Initialize text displays
        UpdateFaceDisplay();
        UpdateClothingDisplay();
        UpdateSkinColorDisplay();
    }
    
    private void UpdateCharacterPreview()
    {
        // Show/hide models based on gender
        if (maleCharacterPreview != null)
            maleCharacterPreview.SetActive(isMale);
            
        if (femaleCharacterPreview != null)
            femaleCharacterPreview.SetActive(!isMale);
            
        // Get active model renderer
        SkinnedMeshRenderer activeRenderer = null;
        if (isMale && maleCharacterPreview != null)
        {
            activeRenderer = maleCharacterPreview.GetComponentInChildren<SkinnedMeshRenderer>();
        }
        else if (!isMale && femaleCharacterPreview != null)
        {
            activeRenderer = femaleCharacterPreview.GetComponentInChildren<SkinnedMeshRenderer>();
        }
        
        characterRenderer = activeRenderer;
        
        if (characterRenderer == null) return;
        
        // Update face material
        if (currentFaceIndex >= 0 && currentFaceIndex < faceMaterials.Count)
        {
            Material[] materials = characterRenderer.materials;
            if (materials.Length > 0)
            {
                materials[0] = faceMaterials[currentFaceIndex];
                characterRenderer.materials = materials;
            }
        }
        
        // Update clothing material
        if (currentClothingIndex >= 0 && currentClothingIndex < clothingMaterials.Count)
        {
            Material[] materials = characterRenderer.materials;
            if (materials.Length > 1)
            {
                materials[1] = clothingMaterials[currentClothingIndex];
                characterRenderer.materials = materials;
            }
        }
        
        // Update skin color
        if (currentSkinColorIndex >= 0 && currentSkinColorIndex < skinColors.Count)
        {
            Material[] materials = characterRenderer.materials;
            if (materials.Length > 0)
            {
                // Create a copy of the material to avoid changing the original
                Material faceMaterial = new Material(materials[0]);
                faceMaterial.color = skinColors[currentSkinColorIndex];
                materials[0] = faceMaterial;
                characterRenderer.materials = materials;
            }
        }
    }
    
    // Face selection methods
    private void OnPreviousFaceClicked()
    {
        currentFaceIndex--;
        if (currentFaceIndex < 0)
            currentFaceIndex = faceMaterials.Count - 1;
            
        UpdateFaceDisplay();
        UpdateCharacterPreview();
    }
    
    private void OnNextFaceClicked()
    {
        currentFaceIndex++;
        if (currentFaceIndex >= faceMaterials.Count)
            currentFaceIndex = 0;
            
        UpdateFaceDisplay();
        UpdateCharacterPreview();
    }
    
    private void UpdateFaceDisplay()
    {
        if (faceNameText != null && faceMaterials.Count > 0)
        {
            faceNameText.text = $"Face {currentFaceIndex + 1}/{faceMaterials.Count}";
        }
    }
    
    // Clothing selection methods
    private void OnPreviousClothingClicked()
    {
        currentClothingIndex--;
        if (currentClothingIndex < 0)
            currentClothingIndex = clothingMaterials.Count - 1;
            
        UpdateClothingDisplay();
        UpdateCharacterPreview();
    }
    
    private void OnNextClothingClicked()
    {
        currentClothingIndex++;
        if (currentClothingIndex >= clothingMaterials.Count)
            currentClothingIndex = 0;
            
        UpdateClothingDisplay();
        UpdateCharacterPreview();
    }
    
    private void UpdateClothingDisplay()
    {
        if (clothingNameText != null && clothingMaterials.Count > 0)
        {
            clothingNameText.text = $"Clothing {currentClothingIndex + 1}/{clothingMaterials.Count}";
        }
    }
    
    // Skin color selection methods
    private void OnPreviousSkinColorClicked()
    {
        currentSkinColorIndex--;
        if (currentSkinColorIndex < 0)
            currentSkinColorIndex = skinColors.Count - 1;
            
        UpdateSkinColorDisplay();
        UpdateCharacterPreview();
    }
    
    private void OnNextSkinColorClicked()
    {
        currentSkinColorIndex++;
        if (currentSkinColorIndex >= skinColors.Count)
            currentSkinColorIndex = 0;
            
        UpdateSkinColorDisplay();
        UpdateCharacterPreview();
    }
    
    private void UpdateSkinColorDisplay()
    {
        if (skinColorNameText != null && skinColors.Count > 0)
        {
            skinColorNameText.text = $"Skin Color {currentSkinColorIndex + 1}/{skinColors.Count}";
        }
    }
    
    // Gender selection methods
    private void OnMaleToggleChanged(bool isOn)
    {
        if (isOn)
        {
            isMale = true;
            if (femaleToggle != null)
                femaleToggle.isOn = false;
                
            UpdateCharacterPreview();
        }
    }
    
    private void OnFemaleToggleChanged(bool isOn)
    {
        if (isOn)
        {
            isMale = false;
            if (maleToggle != null)
                maleToggle.isOn = false;
                
            UpdateCharacterPreview();
        }
    }
    
    // Randomization method
    private void OnRandomizeClicked()
    {
        // Randomize all character attributes
        if (faceMaterials.Count > 0)
        {
            currentFaceIndex = Random.Range(0, faceMaterials.Count);
        }
        
        if (clothingMaterials.Count > 0)
        {
            currentClothingIndex = Random.Range(0, clothingMaterials.Count);
        }
        
        if (skinColors.Count > 0)
        {
            currentSkinColorIndex = Random.Range(0, skinColors.Count);
        }
        
        // Randomize gender
        bool randomGender = Random.Range(0, 2) == 0;
        if (maleToggle != null)
            maleToggle.isOn = randomGender;
            
        if (femaleToggle != null)
            femaleToggle.isOn = !randomGender;
            
        isMale = randomGender;
        
        // Update UI and preview
        UpdateFaceDisplay();
        UpdateClothingDisplay();
        UpdateSkinColorDisplay();
        UpdateCharacterPreview();
    }
    
    // Confirmation and navigation methods
    private void OnConfirmClicked()
    {
        // Save character creation data
        SaveCharacterData();
        
        // Return to main menu
        if (MainMenuManager.Instance != null)
        {
            MainMenuManager.Instance.ShowMainMenu();
        }
    }
    
    private void OnBackClicked()
    {
        // Return to main menu
        if (MainMenuManager.Instance != null)
        {
            MainMenuManager.Instance.ShowMainMenu();
        }
    }
    
    private void SaveCharacterData()
    {
        // Save character creation data to PlayerPrefs or a save file
        PlayerPrefs.SetInt("CharacterFace", currentFaceIndex);
        PlayerPrefs.SetInt("CharacterClothing", currentClothingIndex);
        PlayerPrefs.SetInt("CharacterSkinColor", currentSkinColorIndex);
        PlayerPrefs.SetInt("CharacterGender", isMale ? 1 : 0);
        PlayerPrefs.Save();
        
        Debug.Log("Character data saved successfully!");
    }
    
    // Public methods for external control
    public void Show()
    {
        gameObject.SetActive(true);
    }
    
    public void Hide()
    {
        gameObject.SetActive(false);
    }
    
    // Get current character data
    public CharacterData GetCharacterData()
    {
        return new CharacterData
        {
            faceIndex = currentFaceIndex,
            clothingIndex = currentClothingIndex,
            skinColorIndex = currentSkinColorIndex,
            isMale = isMale
        };
    }
}

// Data structure for character information
public struct CharacterData
{
    public int faceIndex;
    public int clothingIndex;
    public int skinColorIndex;
    public bool isMale;
}