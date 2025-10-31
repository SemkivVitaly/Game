using UnityEngine;
using UnityEngine.UI; // Still needed for Image
using TMPro; // Use TextMeshPro
using System.Collections; // Required for Coroutines

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Panels")]
    [SerializeField, Tooltip("Parent GameObject for all primary HUD elements.")]
    private GameObject hudPanel;
    [SerializeField, Tooltip("Panel that shows interaction prompts.")]
    private GameObject interactionPromptPanel;
    [SerializeField, Tooltip("Panel for displaying NPC dialogue.")]
    private GameObject dialoguePanel;
    [SerializeField, Tooltip("Panel for showing temporary notifications.")]
    private GameObject notificationPanel;

    [Header("Interaction Prompt")]
    [SerializeField]
    private TextMeshProUGUI interactionPromptText;

    [Header("Dialogue Components")]
    [SerializeField]
    private TextMeshProUGUI dialogueNameText;
    [SerializeField]
    private TextMeshProUGUI dialogueText;

    [Header("Notification Components")]
    [SerializeField]
    private TextMeshProUGUI notificationTitleText;
    [SerializeField]
    private TextMeshProUGUI notificationMessageText;
    [SerializeField]
    private Image notificationIcon;
    [SerializeField]
    private Image notificationBackground;

    private Coroutine _notificationCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Another instance of UIManager found, destroying this one.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeUI();
    }

    private void InitializeUI()
    {
        // Hide all pop-up panels by default
        if (interactionPromptPanel != null) interactionPromptPanel.SetActive(false);
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (notificationPanel != null) notificationPanel.SetActive(false);
    }

    public void ShowInteractionPrompt(string prompt)
    {
        if (interactionPromptPanel == null || interactionPromptText == null) return;

        interactionPromptText.text = prompt;
        interactionPromptPanel.SetActive(true);
    }

    public void HideInteractionPrompt()
    {
        if (interactionPromptPanel != null) interactionPromptPanel.SetActive(false);
    }

    public void ShowDialogue(string npcName, string dialogue)
    {
        if (dialoguePanel == null || dialogueNameText == null || dialogueText == null) return;

        dialogueNameText.text = npcName;
        dialogueText.text = dialogue;
        dialoguePanel.SetActive(true);
    }

    public void HideDialogue()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    public void ShowNotification(string title, string message, float duration = 3f)
    {
        if (notificationPanel == null || notificationTitleText == null || notificationMessageText == null) return;

        notificationTitleText.text = title;
        notificationMessageText.text = message;

        // If a notification is already showing, stop its hide timer
        if (_notificationCoroutine != null)
        {
            StopCoroutine(_notificationCoroutine);
        }

        notificationPanel.SetActive(true);
        _notificationCoroutine = StartCoroutine(HideNotificationAfterSeconds(duration));
    }

    private IEnumerator HideNotificationAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (notificationPanel != null) notificationPanel.SetActive(false);
        _notificationCoroutine = null;
    }

    public void HideNotification()
    {
        if (_notificationCoroutine != null)
        {
            StopCoroutine(_notificationCoroutine);
            _notificationCoroutine = null;
        }
        if (notificationPanel != null) notificationPanel.SetActive(false);
    }

    /// <summary>
    /// Toggles the visibility of the main heads-up display.
    /// </summary>
    /// <param name="show">True to show the HUD, false to hide it.</param>
    public void ShowHUD(bool show)
    {
        if (hudPanel != null)
        {
            hudPanel.SetActive(show);
        }
        else
        {
            Debug.LogWarning("HUD Panel is not assigned in the UIManager.");
        }
    }
}