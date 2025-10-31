using UnityEngine;
using System.Collections.Generic;
using BumStorane.Networking;

// It's good practice to place components in a namespace to avoid naming conflicts.
namespace YourGame.UI
{
    /// <summary>
    /// Manages the main menu UI, including panel navigation and interactions
    /// with other systems like settings and lobby management.
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        [Header("UI Panels")]
        [Tooltip("The main menu panel with play, settings, and quit buttons.")]
        [SerializeField] private GameObject mainMenuPanel;

        [Tooltip("The panel for adjusting game settings.")]
        [SerializeField] private GameObject settingsPanel;

        [Tooltip("The panel for creating and joining game lobbies.")]
        [SerializeField] private GameObject lobbyPanel;

        [Header("Dependencies")]
        [Tooltip("Reference to the SteamLobbyManager for multiplayer functionality.")]
        [SerializeField] private SteamLobbyManager steamLobbyManager;

        [Tooltip("Reference to the SettingsManager for handling game settings.")]
        [SerializeField] private SettingsManager settingsManager;

        private List<GameObject> _allPanels;

        private void Awake()
        {
            // Validate that all essential references are assigned in the Inspector.
            // This "fail-fast" approach is crucial for avoiding hard-to-debug runtime errors.
            if (mainMenuPanel == null || settingsPanel == null || lobbyPanel == null)
            {
                Debug.LogError($"One or more UI panels are not assigned in the Inspector on {gameObject.name}. Disabling component.", this);
                enabled = false;
                return;
            }

            if (steamLobbyManager == null)
            {
                Debug.LogError($"{nameof(SteamLobbyManager)} is not assigned in the Inspector on {gameObject.name}. Lobby functionality will be unavailable.", this);
            }

            if (settingsManager == null)
            {
                Debug.LogError($"{nameof(SettingsManager)} is not assigned in the Inspector on {gameObject.name}. Settings functionality will be unavailable.", this);
            }
            
            // Cache all panels in a list for easier management.
            _allPanels = new List<GameObject> { mainMenuPanel, settingsPanel, lobbyPanel };
        }

        private void Start()
        {
            // Show the main menu panel by default when the scene starts.
            ShowPanel(mainMenuPanel);
        }

        #region UI Button Handlers

        // --- Main Menu ---
        public void OnPlayButton() => ShowPanel(lobbyPanel);
        public void OnSettingsButton() => ShowPanel(settingsPanel);
        public void OnQuitButton()
        {
            Debug.Log("Quit button pressed.");
            #if UNITY_EDITOR
            // In the editor, stop playing.
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            // In a build, quit the application.
            Application.Quit();
            #endif
        }

        // --- Lobby Panel ---
        public void OnCreateLobbyButton() => steamLobbyManager?.CreateLobby(4, true);
        public void OnJoinLobbyButton()
        {
            // This requires a lobby browser UI to select a lobby ID.
            Debug.Log("Join Lobby functionality requires a UI to browse and select lobbies.");
        }
        public void OnBackFromLobbyButton() => ShowPanel(mainMenuPanel);

        // --- Settings Panel ---
        public void OnBackFromSettingsButton() => ShowPanel(mainMenuPanel);
        public void OnMasterVolumeChanged(float volume) => settingsManager?.SetMasterVolume(volume);
        public void OnMusicVolumeChanged(float volume) => settingsManager?.SetMusicVolume(volume);
        public void OnSFXVolumeChanged(float volume) => settingsManager?.SetSFXVolume(volume);

        #endregion

        /// <summary>
        /// Activates the specified panel and deactivates all others.
        /// </summary>
        /// <param name="panelToShow">The UI panel to make visible.</param>
        private void ShowPanel(GameObject panelToShow)
        {
            if (panelToShow == null)
            {
                Debug.LogWarning("Attempted to show a null panel.", this);
                return;
            }

            // Iterate through all cached panels.
            foreach (var panel in _allPanels)
            {
                // Activate the panel if it's the one we want to show, otherwise deactivate it.
                panel.SetActive(panel == panelToShow);
            }
        }
    }
}