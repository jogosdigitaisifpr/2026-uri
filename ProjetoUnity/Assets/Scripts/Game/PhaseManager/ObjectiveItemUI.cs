using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectiveItemUI : MonoBehaviour
{
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Image statusIcon;
    [SerializeField] private Sprite pendingSprite;
    [SerializeField] private Sprite completedSprite;
    [SerializeField] private Color pendingColor = Color.white;
    [SerializeField] private Color completedColor = Color.green;

    private PhaseObjective targetObjective;

    public void Setup(PhaseObjective objective)
    {
        targetObjective = objective;

        if(descriptionText != null)
        {
            string desc = objective.GetDescription();
            if(targetObjective.isRequiredForCompletion) descriptionText.text += " (*)";
            descriptionText.text = desc;
        }
        

        targetObjective.OnObjectiveStateChanged += OnStateChanged;
        UpdateVisuals(targetObjective.isCompleted);
    }

    private void OnDestroy()
    {
        if(targetObjective != null)
        {
            targetObjective.OnObjectiveStateChanged -= OnStateChanged;
        }
    }

    private void OnStateChanged(PhaseObjective objective, bool isCompleted)
    {
        UpdateVisuals(isCompleted);
    }

    private void UpdateVisuals(bool isCompleted)
    {
        if(statusIcon != null) statusIcon.sprite = isCompleted ? completedSprite : pendingSprite;

        if(descriptionText != null) descriptionText.color = isCompleted ? completedColor : pendingColor;
    }
}
