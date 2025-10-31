using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// A ScriptableObject that holds the data for a single dialogue sequence.
/// This allows designers to create and edit dialogue in the Unity Editor.
/// </summary>
[CreateAssetMenu(fileName = "New Dialogue", menuName = "Game/Dialogue Asset")]
public class DialogueAsset : ScriptableObject
{
    [Tooltip("The name of the character speaking.")]
    [SerializeField] private string npcName;

    [Tooltip("The lines of dialogue for this sequence.")]
    [SerializeField, TextArea(3, 10)] private string[] dialogueLines;

    public string NpcName => npcName;
    public IReadOnlyList<string> DialogueLines => dialogueLines;
}

/// <summary>
/// Manages the state of conversations in the game.
/// It handles starting, advancing, and ending dialogues, and communicates state changes via events.
/// </summary>
public class DialogueSystem : MonoBehaviour
{
    /// <summary>
    /// Private class to hold the runtime state of an active dialogue.
    /// </summary>
    private class DialogueState
    {
        public DialogueAsset Asset { get; }
        public int CurrentLineIndex { get; set; }

        public DialogueState(DialogueAsset asset)
        {
            Asset = asset;
            CurrentLineIndex = -1; // Start at -1, so the first advance goes to 0
        }
    }

    private readonly Stack<DialogueState> _dialogueStack = new Stack<DialogueState>();

    /// <summary>
    /// Fired when a new dialogue sequence begins.
    /// Parameters: Speaker Name (string), First Line (string)
    /// </summary>
    public event System.Action<string, string> OnDialogueStarted;

    /// <summary>
    /// Fired when the dialogue advances to the next line.
    /// Parameters: Speaker Name (string), New Line (string)
    /// </summary>
    public event System.Action<string, string> OnDialogueLineChanged;

    /// <summary>
    /// Fired when the current dialogue sequence ends.
    /// </summary>
    public event System.Action OnDialogueEnded;

    /// <summary>
    /// Gets a value indicating whether a dialogue is currently active.
    /// </summary>
    public bool IsInDialogue => _dialogueStack.Count > 0;

    /// <summary>
    /// Gets the name of the current speaker. Returns null if not in a dialogue.
    /// </summary>
    public string CurrentSpeakerName => IsInDialogue ? _dialogueStack.Peek().Asset.NpcName : null;

    /// <summary>
    /// Starts a new dialogue sequence using the provided asset.
    /// If another dialogue is active, it will be paused and this new one will be stacked on top.
    /// </summary>
    /// <param name="dialogueAsset">The dialogue data asset to start.</param>
    public void StartDialogue(DialogueAsset dialogueAsset)
    {
        if (dialogueAsset == null || dialogueAsset.DialogueLines.Count == 0)
        {
            Debug.LogWarning("Attempted to start a null or empty dialogue asset.");
            return;
        }

        var newState = new DialogueState(dialogueAsset);
        _dialogueStack.Push(newState);

        // Immediately advance to the first line
        AdvanceDialogueState(newState, isFirstLine: true);
    }

    /// <summary>
    /// Advances the current dialogue to the next line. If the dialogue is over, it ends.
    /// If the dialogue was interrupted, it will resume the previous one.
    /// </summary>
    public void ContinueDialogue()
    {
        if (!IsInDialogue) return;

        DialogueState currentState = _dialogueStack.Peek();
        AdvanceDialogueState(currentState, isFirstLine: false);
    }

    /// <summary>
    /// Forcefully ends the current dialogue immediately.
    /// </summary>
    public void EndDialogue()
    {
        if (!IsInDialogue) return;

        _dialogueStack.Pop();
        OnDialogueEnded?.Invoke();

        // If there was a dialogue on the stack before this one, resume it.
        if (IsInDialogue)
        {
            ResumeInterruptedDialogue();
        }
    }

    private void AdvanceDialogueState(DialogueState state, bool isFirstLine)
    {
        state.CurrentLineIndex++;

        if (state.CurrentLineIndex >= state.Asset.DialogueLines.Count)
        {
            EndDialogue();
        }
        else
        {
            string currentLine = state.Asset.DialogueLines[state.CurrentLineIndex];
            if (isFirstLine)
            {
                OnDialogueStarted?.Invoke(state.Asset.NpcName, currentLine);
            }
            else
            {
                OnDialogueLineChanged?.Invoke(state.Asset.NpcName, currentLine);
            }
        }
    }

    private void ResumeInterruptedDialogue()
    {
        DialogueState resumedState = _dialogueStack.Peek();
        string currentLine = resumedState.Asset.DialogueLines[resumedState.CurrentLineIndex];
        // We use OnDialogueLineChanged here to signify a return to a previous state,
        // rather than starting a brand new conversation.
        OnDialogueLineChanged?.Invoke(resumedState.Asset.NpcName, currentLine);
    }
}