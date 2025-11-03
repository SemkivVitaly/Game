using UnityEngine;
using UnityEngine.UI;
using Steamworks;
using System.Collections.Generic;

// Управляет логикой меню лобби.
public class LobbyMenuManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Button hostButton;
    [SerializeField] private Button findLobbiesButton;
    [SerializeField] private Button backButton;
    [SerializeField] private GameObject lobbyListPanel;
    [SerializeField] private Transform lobbyListContent;
    [SerializeField] private GameObject lobbyEntryPrefab;
    
    [Header("Lobby Creation")]
    [SerializeField] private InputField lobbyNameInput;
    [SerializeField] private InputField lobbyPasswordInput;
    [SerializeField] private Toggle privateLobbyToggle;
    [SerializeField] private Button createLobbyButton;
    [SerializeField] private GameObject createLobbyPanel;

    private List<GameObject> lobbyEntryObjects = new List<GameObject>();

    private void Start()
    {
        if (hostButton != null)
            hostButton.onClick.AddListener(OnHostButtonClicked);
            
        if (findLobbiesButton != null)
            findLobbiesButton.onClick.AddListener(OnFindLobbiesButtonClicked);
            
        if (backButton != null)
            backButton.onClick.AddListener(OnBackButtonClicked);
            
        if (createLobbyButton != null)
            createLobbyButton.onClick.AddListener(OnCreateLobbyButtonClicked);
            
        if (lobbyListPanel != null)
            lobbyListPanel.SetActive(false);
            
        if (createLobbyPanel != null)
            createLobbyPanel.SetActive(false);
    }

    private void OnHostButtonClicked()
    {
        if (createLobbyPanel != null)
            createLobbyPanel.SetActive(true);
    }

    private void OnFindLobbiesButtonClicked()
    {
        SteamLobbyManager.Instance.FindLobbies();
        
        // Show lobby list panel
        if (lobbyListPanel != null)
            lobbyListPanel.SetActive(true);
            
        // Hide create lobby panel if it's open
        if (createLobbyPanel != null)
            createLobbyPanel.SetActive(false);
            
        // Refresh lobby list after a short delay to allow Steam to respond
        Invoke(nameof(RefreshLobbyList), 1f);
    }

    private void OnBackButtonClicked()
    {
        if (lobbyListPanel != null)
            lobbyListPanel.SetActive(false);
            
        if (createLobbyPanel != null)
            createLobbyPanel.SetActive(false);
    }

    private void OnCreateLobbyButtonClicked()
    {
        string lobbyName = "Game Lobby";
        if (lobbyNameInput != null && !string.IsNullOrEmpty(lobbyNameInput.text))
        {
            lobbyName = lobbyNameInput.text;
        }
        
        string password = "";
        bool isPrivate = false;
        
        if (privateLobbyToggle != null)
        {
            isPrivate = privateLobbyToggle.isOn;
        }
        
        if (isPrivate && lobbyPasswordInput != null && !string.IsNullOrEmpty(lobbyPasswordInput.text))
        {
            password = lobbyPasswordInput.text;
        }
        
        SteamLobbyManager.Instance.HostLobby(lobbyName, isPrivate, password);
        
        // Hide create lobby panel
        if (createLobbyPanel != null)
            createLobbyPanel.SetActive(false);
    }

    private void RefreshLobbyList()
    {
        // Clear existing lobby entries
        foreach (GameObject entry in lobbyEntryObjects)
        {
            Destroy(entry);
        }
        lobbyEntryObjects.Clear();

        // Create new lobby entries
        foreach (CSteamID lobbyId in SteamLobbyManager.Instance.availableLobbies)
        {
            if (lobbyEntryPrefab != null && lobbyListContent != null)
            {
                GameObject lobbyEntry = Instantiate(lobbyEntryPrefab, lobbyListContent);
                LobbyEntryUI entryUI = lobbyEntry.GetComponent<LobbyEntryUI>();
                
                if (entryUI != null)
                {
                    entryUI.Setup(lobbyId, this);
                }
                
                lobbyEntryObjects.Add(lobbyEntry);
            }
        }
    }

    public void JoinLobby(CSteamID lobbyId)
    {
        // Check if lobby requires password
        string passwordRequired = SteamMatchmaking.GetLobbyData(lobbyId, "PasswordRequired");
        if (passwordRequired == "true")
        {
            // Show password input dialog
            ShowPasswordDialog(lobbyId);
        }
        else
        {
            SteamLobbyManager.Instance.JoinLobby(lobbyId);
        }
    }
    
    private void ShowPasswordDialog(CSteamID lobbyId)
    {
        // In a real implementation, you would show a password input dialog
        // For now, we'll just join without password validation
        SteamLobbyManager.Instance.JoinLobby(lobbyId);
    }
}