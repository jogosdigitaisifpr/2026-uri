using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ObjectivesUI : MonoBehaviour
{
    [Header("Retractable Window")]
    [SerializeField] private GameObject contentPanel;
    [SerializeField] private Button toggleButton;

    [Header("Objectives List")]
    [SerializeField] private Transform objectivesContainer;
    [SerializeField] private GameObject objectiveItemPrefab;

    [Header("Finish Phase Button")]
    [SerializeField] private Button finishPhaseButton;

    [Header("Confirmation Window")]
    [SerializeField] private GameObject confirmationWindow;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    private bool isExpanded;
    private List<ObjectiveItemUI> spawnedItems = new List<ObjectiveItemUI>();

    private void Awake()
    {
        if(toggleButton != null) toggleButton.onClick.AddListener(TogglePanel);
        if(finishPhaseButton != null) finishPhaseButton.onClick.AddListener(ShowConfirmationWindow);
        if(yesButton != null) yesButton.onClick.AddListener(OnConfirmFinish);
        if(noButton != null) noButton.onClick.AddListener(HideConfirmationWindow);
    }

    private void Start()
    {
        if(confirmationWindow != null) confirmationWindow.SetActive(false);
        if(finishPhaseButton != null) finishPhaseButton.gameObject.SetActive(false);

        BuildObjectiveList();
    }

    private void OnEnable()
    {
        PhaseManager.OnCanCompletePhaseChanged += UpdateFinishButtonState;
    }

    private void OnDisable()
    {
        PhaseManager.OnCanCompletePhaseChanged -= UpdateFinishButtonState;
    }

    private void BuildObjectiveList()
    {
        foreach(Transform child in objectivesContainer) Destroy(child.gameObject);
        spawnedItems.Clear();

        if(PhaseManager.instance == null) return;

        foreach(var obj in PhaseManager.instance.objectives)
        {
            GameObject itemObj = Instantiate(objectiveItemPrefab, objectivesContainer);
            ObjectiveItemUI itemUI = itemObj.GetComponent<ObjectiveItemUI>();

            if(itemUI != null)
            {
                itemUI.Setup(obj);
                spawnedItems.Add(itemUI);
            }
        }
    }

    public void TogglePanel()
    {
        isExpanded = !isExpanded;
        if(contentPanel != null) contentPanel.SetActive(isExpanded);
    }

    public void UpdateFinishButtonState(bool canComplete)
    {
        if(finishPhaseButton != null) finishPhaseButton.gameObject.SetActive(canComplete);
    }

    public void ShowConfirmationWindow()
    {
        if(confirmationWindow != null) 
        {
            Time.timeScale = 0f;
            confirmationWindow.SetActive(true);
        }
    }

    public void HideConfirmationWindow()
    {
        if(confirmationWindow != null)
        {
            Time.timeScale = 1f;
            confirmationWindow.SetActive(false);
        }
    }

    public void OnConfirmFinish()
    {
        HideConfirmationWindow();

        if(PhaseManager.instance != null) PhaseManager.instance.ConfirmCompletePhase();
    }
}
