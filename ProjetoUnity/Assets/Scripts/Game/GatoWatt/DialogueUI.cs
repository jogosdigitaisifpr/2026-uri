using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;

public class DialogueUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private GameObject blockInteractions;
    [SerializeField] private TMP_Text speakerNameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Image mascotImage;

    [Header("Buttons")]
    [SerializeField] private Button nextButton;
    [SerializeField] private Button prevButton;
    [SerializeField] private Button skipButton;

    [Header("Settings")]
    [SerializeField] private float typingSpeed = 0.02f;

    [SerializeField] private EventReference gatoSom;

    private Coroutine typingCoroutine;
    private bool isTyping = false;
    private string currentFullText = "";

    public event Action OnNextClicked;
    public event Action OnPrevClicked;
    public event Action OnSkipClicked;

    private void OnEnable()
    {
        nextButton.onClick.AddListener(() => HandleNextClick());
        prevButton.onClick.AddListener(() => OnPrevClicked?.Invoke());
        skipButton.onClick.AddListener(() => OnSkipClicked?.Invoke());
    }

    private void OnDisable()
    {
        nextButton.onClick.RemoveAllListeners();
        prevButton.onClick.RemoveAllListeners();
        skipButton.onClick.RemoveAllListeners();
    }

    public void ShowPanel(bool show)
    {
        blockInteractions.SetActive(show);
        dialoguePanel.SetActive(show);

        /*if(show)
    {
        RuntimeManager.PlayOneShot(gatoSom);
    }*/
    }

    public void UpdateLine(DialogueLine line, bool canGoBack)
    {
        speakerNameText.text = line.speakerName;

        if(SkinManager.Instance != null)
        {
            Sprite currentSprite = SkinManager.Instance.GetCurrentSprite(line.mascotPose);

            if(currentSprite != null)
            {
                mascotImage.sprite = currentSprite;
                mascotImage.enabled = true;
                RuntimeManager.PlayOneShot(gatoSom);
            }
        }
        else mascotImage.enabled = false;

        prevButton.interactable = canGoBack;

        StopTyping();
        
        currentFullText = line.text;
        typingCoroutine = StartCoroutine(TypeText(currentFullText));
    }

    private void StopTyping()
    {
        if(typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
        isTyping = false;
    }

    private IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach(char c in text.ToCharArray())
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    private void HandleNextClick()
    {
        if(isTyping)
        {
            if(typingCoroutine != null) StopCoroutine(typingCoroutine);

            dialogueText.text = currentFullText;
            isTyping = false;
        }
        else OnNextClicked?.Invoke();
    }
}
