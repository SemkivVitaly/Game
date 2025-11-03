using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

// Управляет меню создания персонажа
public class CharacterCreationManager : MonoBehaviour
{
    [Header("Character Visuals")]
    [SerializeField] private SkinnedMeshRenderer characterRenderer;
    
    [Header("Face Selection")]
    [SerializeField] private Dropdown faceDropdown;
    [SerializeField] private List<Material> faceMaterials;
    
    [Header("Clothing Selection")]
    [SerializeField] private Dropdown clothingDropdown;
    [SerializeField] private List<Material> clothingMaterials;
    
    [Header("Skin Color")]
    [SerializeField] private Dropdown skinColorDropdown;
    [SerializeField] private List<Color> skinColors;
    
    [Header("Gender Selection")]
    [SerializeField] private Toggle maleToggle;
    [SerializeField] private Toggle femaleToggle;
    
    [Header("Preview")]
    [SerializeField] private GameObject maleModel;
    [SerializeField] private GameObject femaleModel;
    
    private int selectedFaceIndex = 0;
    private int selectedClothingIndex = 0;
    private int selectedSkinColorIndex = 0;
    private bool isMale = true;
    
    private void Start()
    {
        SetupUI();
        UpdateCharacterPreview();
    }
    
    private void SetupUI()
    {
        // Setup face dropdown
        if (faceDropdown != null && faceMaterials.Count > 0)
        {
            faceDropdown.ClearOptions();
            List<string> faceOptions = new List<string>();
            for (int i = 0; i < faceMaterials.Count; i++)
            {
                faceOptions.Add("Face " + (i + 1));
            }
            faceDropdown.AddOptions(faceOptions);
            faceDropdown.onValueChanged.AddListener(OnFaceChanged);
        }
        
        // Setup clothing dropdown
        if (clothingDropdown != null && clothingMaterials.Count > 0)
        {
            clothingDropdown.ClearOptions();
            List<string> clothingOptions = new List<string>();
            for (int i = 0; i < clothingMaterials.Count; i++)
            {
                clothingOptions.Add("Clothing " + (i + 1));
            }
            clothingDropdown.AddOptions(clothingOptions);
            clothingDropdown.onValueChanged.AddListener(OnClothingChanged);
        }
        
        // Setup skin color dropdown
        if (skinColorDropdown != null && skinColors.Count > 0)
        {
            skinColorDropdown.ClearOptions();
            List<string> skinOptions = new List<string>();
            for (int i = 0; i < skinColors.Count; i++)
            {
                skinOptions.Add("Skin Color " + (i + 1));
            }
            skinColorDropdown.AddOptions(skinOptions);
            skinColorDropdown.onValueChanged.AddListener(OnSkinColorChanged);
        }
        
        // Setup gender toggles
        if (maleToggle != null)
        {
            maleToggle.onValueChanged.AddListener(OnMaleToggleChanged);
        }
        
        if (femaleToggle != null)
        {
            femaleToggle.onValueChanged.AddListener(OnFemaleToggleChanged);
        }
    }
    
    public void OnFaceChanged(int index)
    {
        selectedFaceIndex = index;
        UpdateCharacterPreview();
    }
    
    public void OnClothingChanged(int index)
    {
        selectedClothingIndex = index;
        UpdateCharacterPreview();
    }
    
    public void OnSkinColorChanged(int index)
    {
        selectedSkinColorIndex = index;
        UpdateCharacterPreview();
    }
    
    public void OnMaleToggleChanged(bool isOn)
    {
        if (isOn)
        {
            isMale = true;
            if (femaleToggle != null) femaleToggle.isOn = false;
            UpdateCharacterPreview();
        }
    }
    
    public void OnFemaleToggleChanged(bool isOn)
    {
        if (isOn)
        {
            isMale = false;
            if (maleToggle != null) maleToggle.isOn = false;
            UpdateCharacterPreview();
        }
    }
    
    private void UpdateCharacterPreview()
    {
        // Show/hide models based on gender
        if (maleModel != null) maleModel.SetActive(isMale);
        if (femaleModel != null) femaleModel.SetActive(!isMale);
        
        // Get active model
        GameObject activeModel = isMale ? maleModel : femaleModel;
        if (activeModel == null) return;
        
        // Update face material
        if (selectedFaceIndex >= 0 && selectedFaceIndex < faceMaterials.Count)
        {
            SkinnedMeshRenderer faceRenderer = activeModel.GetComponentInChildren<SkinnedMeshRenderer>();
            if (faceRenderer != null)
            {
                faceRenderer.material = faceMaterials[selectedFaceIndex];
            }
        }
        
        // Update clothing material
        if (selectedClothingIndex >= 0 && selectedClothingIndex < clothingMaterials.Count)
        {
            SkinnedMeshRenderer clothingRenderer = activeModel.GetComponentInChildren<SkinnedMeshRenderer>();
            if (clothingRenderer != null)
            {
                clothingRenderer.material = clothingMaterials[selectedClothingIndex];
            }
        }
        
        // Update skin color
        if (selectedSkinColorIndex >= 0 && selectedSkinColorIndex < skinColors.Count)
        {
            SkinnedMeshRenderer skinRenderer = activeModel.GetComponentInChildren<SkinnedMeshRenderer>();
            if (skinRenderer != null)
            {
                // This is a simplified approach - in a real implementation, you would
                // typically use a shader property or blend between materials
                skinRenderer.material.color = skinColors[selectedSkinColorIndex];
            }
        }
    }
    
    public void OnRandomizeClicked()
    {
        // Randomize all character attributes
        if (faceDropdown != null && faceMaterials.Count > 0)
        {
            int randomFace = Random.Range(0, faceMaterials.Count);
            faceDropdown.value = randomFace;
        }
        
        if (clothingDropdown != null && clothingMaterials.Count > 0)
        {
            int randomClothing = Random.Range(0, clothingMaterials.Count);
            clothingDropdown.value = randomClothing;
        }
        
        if (skinColorDropdown != null && skinColors.Count > 0)
        {
            int randomSkin = Random.Range(0, skinColors.Count);
            skinColorDropdown.value = randomSkin;
        }
        
        // Randomize gender
        bool randomGender = Random.Range(0, 2) == 0;
        if (maleToggle != null) maleToggle.isOn = randomGender;
        if (femaleToggle != null) femaleToggle.isOn = !randomGender;
    }
    
    public void OnConfirmClicked()
    {
        // Save character creation data
        SaveCharacterData();
        
        // Return to main menu
        if (MainMenuManager.Instance != null)
        {
            MainMenuManager.Instance.ShowMainMenu();
        }
    }
    
    public void OnBackClicked()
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
        PlayerPrefs.SetInt("CharacterFace", selectedFaceIndex);
        PlayerPrefs.SetInt("CharacterClothing", selectedClothingIndex);
        PlayerPrefs.SetInt("CharacterSkinColor", selectedSkinColorIndex);
        PlayerPrefs.SetInt("CharacterGender", isMale ? 1 : 0);
        PlayerPrefs.Save();
    }
}