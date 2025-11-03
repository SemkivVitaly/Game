using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Управляет UI списка серверов
public class ServerListUI : MonoBehaviour
{
    [Header("Main Panel")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private Button createServerButton;
    [SerializeField] private Button refreshButton;
    [SerializeField] private Button backButton;
    
    [Header("Server List")]
    [SerializeField] private Transform serverListContent;
    [SerializeField] private GameObject serverEntryPrefab;
    
    [Header("Create Server Panel")]
    [SerializeField] private GameObject createServerPanel;
    [SerializeField] private TMP_InputField serverNameInput;
    [SerializeField] private TMP_Dropdown serverTypeDropdown;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private Toggle privateServerToggle;
    [SerializeField] private Button confirmCreateButton;
    [SerializeField] private Button cancelCreateButton;
    
    [Header("Password Dialog")]
    [SerializeField] private GameObject passwordDialog;
    [SerializeField] private TMP_InputField passwordDialogInput;
    [SerializeField] private Button confirmPasswordButton;
    [SerializeField] private Button cancelPasswordButton;
    
    [Header("References")]
    [SerializeField] private SteamLobbyManager steamLobbyManager;
    
    private List<GameObject> serverEntryObjects = new List<GameObject>();
    private ulong pendingServerId = 0;
    
    private void Start()
    {
        SetupUI();
        ShowMainPanel();
        // Авто-навигация в зависимости от намерения из главного меню
        string lobbyAction = PlayerPrefs.GetString("LobbyAction", "");
        if (lobbyAction == "Host")
        {
            ShowCreateServerPanel();
        }
        else if (lobbyAction == "Find")
        {
            ShowMainPanel();
        }
        if (!string.IsNullOrEmpty(lobbyAction))
        {
            PlayerPrefs.DeleteKey("LobbyAction");
        }
    }
    
    private void SetupUI()
    {
        // Setup main panel buttons
        if (createServerButton != null)
            createServerButton.onClick.AddListener(ShowCreateServerPanel);
            
        if (refreshButton != null)
            refreshButton.onClick.AddListener(RefreshServerList);
            
        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);
            
        // Setup create server panel
        if (serverTypeDropdown != null)
        {
            serverTypeDropdown.ClearOptions();
            List<string> typeOptions = new List<string> { "Public", "Private" };
            serverTypeDropdown.AddOptions(typeOptions);
            serverTypeDropdown.onValueChanged.AddListener(OnServerTypeChanged);
        }
        
        if (privateServerToggle != null)
            privateServerToggle.onValueChanged.AddListener(OnPrivateServerToggleChanged);
            
        if (confirmCreateButton != null)
            confirmCreateButton.onClick.AddListener(OnConfirmCreateClicked);
            
        if (cancelCreateButton != null)
            cancelCreateButton.onClick.AddListener(ShowMainPanel);
            
        // Setup password dialog
        if (confirmPasswordButton != null)
            confirmPasswordButton.onClick.AddListener(OnConfirmPasswordClicked);
            
        if (cancelPasswordButton != null)
            cancelPasswordButton.onClick.AddListener(CancelPasswordDialog);
            
        // Initialize UI state
        UpdateCreateServerUI();
    }
    
    // Panel navigation methods
    public void ShowMainPanel()
    {
        HideAllPanels();
        if (mainPanel != null)
            mainPanel.SetActive(true);
            
        RefreshServerList();
    }
    
    private void ShowCreateServerPanel()
    {
        HideAllPanels();
        if (createServerPanel != null)
            createServerPanel.SetActive(true);
            
        // Reset input fields
        if (serverNameInput != null)
            serverNameInput.text = "Game Server";
            
        if (passwordInput != null)
            passwordInput.text = "";
            
        if (privateServerToggle != null)
            privateServerToggle.isOn = false;
    }
    
    private void ShowPasswordDialog(ulong serverId)
    {
        pendingServerId = serverId;
        HideAllPanels();
        if (passwordDialog != null)
            passwordDialog.SetActive(true);
            
        if (passwordDialogInput != null)
            passwordDialogInput.text = "";
    }
    
    private void CancelPasswordDialog()
    {
        pendingServerId = 0;
        ShowMainPanel();
    }
    
    private void HideAllPanels()
    {
        if (mainPanel != null)
            mainPanel.SetActive(false);
            
        if (createServerPanel != null)
            createServerPanel.SetActive(false);
            
        if (passwordDialog != null)
            passwordDialog.SetActive(false);
    }
    
    // Server list methods
    public void RefreshServerList()
    {
        if (steamLobbyManager != null)
        {
            steamLobbyManager.FindLobbies();
            Invoke(nameof(UpdateServerList), 1f); // Delay to allow Steam to respond
        }
    }
    
    private void UpdateServerList()
    {
        // Clear existing server entries
        foreach (GameObject entry in serverEntryObjects)
        {
            Destroy(entry);
        }
        serverEntryObjects.Clear();
        
        // Create new server entries
        if (steamLobbyManager != null)
        {
            foreach (Steamworks.CSteamID lobbyId in steamLobbyManager.availableLobbies)
            {
                if (serverEntryPrefab != null && serverListContent != null)
                {
                    GameObject serverEntry = Instantiate(serverEntryPrefab, serverListContent);
                    ServerEntryUI entryUI = serverEntry.GetComponent<ServerEntryUI>();
                    
                    if (entryUI != null)
                    {
                        entryUI.Setup(lobbyId, this);
                    }
                    
                    serverEntryObjects.Add(serverEntry);
                }
            }
        }
    }
    
    // Create server methods
    private void OnServerTypeChanged(int typeIndex)
    {
        if (privateServerToggle != null)
        {
            privateServerToggle.isOn = (typeIndex == 1); // 1 = Private
        }
        UpdateCreateServerUI();
    }
    
    private void OnPrivateServerToggleChanged(bool isPrivate)
    {
        UpdateCreateServerUI();
    }
    
    private void UpdateCreateServerUI()
    {
        bool isPrivate = privateServerToggle != null && privateServerToggle.isOn;
        
        // Show/hide password field based on private server setting
        if (passwordInput != null && passwordInput.gameObject != null)
        {
            passwordInput.gameObject.SetActive(isPrivate);
        }
        
        // Update server type dropdown to match private setting
        if (serverTypeDropdown != null)
        {
            serverTypeDropdown.value = isPrivate ? 1 : 0;
        }
    }
    
    private void OnConfirmCreateClicked()
    {
        string serverName = "Game Server";
        bool isPrivate = false;
        string password = "";
        
        if (serverNameInput != null && !string.IsNullOrEmpty(serverNameInput.text))
        {
            serverName = serverNameInput.text;
        }
        
        if (privateServerToggle != null)
        {
            isPrivate = privateServerToggle.isOn;
        }
        
        if (isPrivate && passwordInput != null && !string.IsNullOrEmpty(passwordInput.text))
        {
            password = passwordInput.text;
        }
        
        // Create server through Steam lobby manager
        if (steamLobbyManager != null)
        {
            steamLobbyManager.HostLobby(serverName, isPrivate, password);
        }
        
        ShowMainPanel();
    }
    
    // Password dialog methods
    private void OnConfirmPasswordClicked()
    {
        string password = "";
        if (passwordDialogInput != null && !string.IsNullOrEmpty(passwordDialogInput.text))
        {
            password = passwordDialogInput.text;
        }
        
        // Join server with password
        if (pendingServerId != 0 && steamLobbyManager != null)
        {
            // In a real implementation, you would validate the password here
            Steamworks.CSteamID lobbyId = new Steamworks.CSteamID(pendingServerId);
            steamLobbyManager.JoinLobby(lobbyId);
        }
        
        pendingServerId = 0;
        ShowMainPanel();
    }
    
    // Server entry interaction methods
    public void JoinServer(Steamworks.CSteamID lobbyId)
    {
        // Check if server requires password
        if (steamLobbyManager != null)
        {
            string passwordRequired = Steamworks.SteamMatchmaking.GetLobbyData(lobbyId, "PasswordRequired");
            if (passwordRequired == "true")
            {
                ShowPasswordDialog(lobbyId.m_SteamID);
            }
            else
            {
                steamLobbyManager.JoinLobby(lobbyId);
            }
        }
    }
    
    // Navigation method
    private void OnBackClicked()
    {
        // Return to main menu
        if (MainMenuManager.Instance != null)
        {
            MainMenuManager.Instance.ShowMainMenu();
        }
    }
    
    // Public methods for external control
    public void Show()
    {
        gameObject.SetActive(true);
        ShowMainPanel();
    }
    
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}

// UI элемент для отображения информации о сервере
public class ServerEntryUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI serverNameText;
    [SerializeField] private TextMeshProUGUI playerCountText;
    [SerializeField] private TextMeshProUGUI serverTypeText;
    [SerializeField] private Button joinButton;
    
    private Steamworks.CSteamID lobbyId;
    private ServerListUI serverListUI;

    private void Start()
    {
        if (joinButton != null)
            joinButton.onClick.AddListener(OnJoinButtonClicked);
    }

    public void Setup(Steamworks.CSteamID lobbyId, ServerListUI serverListUI)
    {
        this.lobbyId = lobbyId;
        this.serverListUI = serverListUI;
        
        // Get server information
        string serverName = Steamworks.SteamMatchmaking.GetLobbyData(lobbyId, "LobbyName");
        if (string.IsNullOrEmpty(serverName))
            serverName = "Game Server";
            
        int memberCount = Steamworks.SteamMatchmaking.GetNumLobbyMembers(lobbyId);
        int maxMembers = 4; // Default value
        
        string maxMembersStr = Steamworks.SteamMatchmaking.GetLobbyData(lobbyId, "MaxPlayers");
        if (int.TryParse(maxMembersStr, out int parsedMaxMembers))
        {
            maxMembers = parsedMaxMembers;
        }
        
        string passwordRequired = Steamworks.SteamMatchmaking.GetLobbyData(lobbyId, "PasswordRequired");
        bool isPrivate = passwordRequired == "true";
        
        // Update UI
        if (serverNameText != null)
            serverNameText.text = serverName;
            
        if (playerCountText != null)
            playerCountText.text = $"{memberCount}/{maxMembers}";
            
        if (serverTypeText != null)
            serverTypeText.text = isPrivate ? "Private" : "Public";
    }

    private void OnJoinButtonClicked()
    {
        if (serverListUI != null && lobbyId.IsValid())
        {
            serverListUI.JoinServer(lobbyId);
        }
    }
}