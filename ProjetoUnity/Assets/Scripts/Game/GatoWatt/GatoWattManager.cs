using System;
using UnityEngine;

public class GatoWattManager : MonoBehaviour
{
    public static GatoWattManager Instance { get; private set; }

    [SerializeField] private DialogueUI dialogueUI;

    private DialogueSequence currentSequence;
    private int currentLineIndex = 0;

    private DialogueSequence hintSequence;

    public event Action OnSequenceCompleted;

    [HideInInspector] public bool gatoWattActive;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        dialogueUI.OnNextClicked += AdvanceLine;
        dialogueUI.OnPrevClicked += GoBackLine;
        dialogueUI.OnSkipClicked += EndSequence;
    }

    private void OnDisable()
    {
        dialogueUI.OnNextClicked -= AdvanceLine;
        dialogueUI.OnPrevClicked -= GoBackLine;
        dialogueUI.OnSkipClicked -= EndSequence;
    }

    public void SetActiveHint(DialogueSequence hint)
    {
        hintSequence = hint;
    }

    public void PlayHint()
    {
        if(Time.timeScale == 0f) return;
        if(gatoWattActive) return;
        
        if(hintSequence != null) PlaySequence(hintSequence);
    }
    public void PlaySequence(DialogueSequence sequence)
    {
        if(Time.timeScale == 0f) return;
        if(sequence == null || sequence.lines.Count == 0) return;
        if(gatoWattActive && currentSequence == sequence) return;

        gatoWattActive = true;

        currentSequence = sequence;
        currentLineIndex = 0;

        dialogueUI.ShowPanel(true);
        DisplayCurrentLine();
    }

    private void DisplayCurrentLine()
    {
        bool canGoBack = currentLineIndex > 0;
        DialogueLine currentLine = currentSequence.lines[currentLineIndex];

        dialogueUI.UpdateLine(currentLine, canGoBack);

        if(HighlightManager.Instance != null)
        {
            if(!string.IsNullOrEmpty(currentLine.highlightTargetID))
            {
                HighlightManager.Instance.Highlight(currentLine.highlightTargetID);
            }
            else
            {
                HighlightManager.Instance.ClearHighlight();
            }
        }
    }

    private void AdvanceLine()
    {
        if(Time.timeScale == 0f) return;

        currentLineIndex++;

        if(currentLineIndex < currentSequence.lines.Count) DisplayCurrentLine();
        else EndSequence();
    }

    private void GoBackLine()
    {
        if(Time.timeScale == 0f) return;

        if(currentLineIndex > 0)
        {
            currentLineIndex--;
            DisplayCurrentLine();
        }
    }

    public void EndSequence()
    {
        if(Time.timeScale == 0f) return;
        
        dialogueUI.ShowPanel(false);
        HighlightManager.Instance.ClearHighlight();

        currentSequence = null;
        OnSequenceCompleted?.Invoke();

        gatoWattActive = false;
    }
}
