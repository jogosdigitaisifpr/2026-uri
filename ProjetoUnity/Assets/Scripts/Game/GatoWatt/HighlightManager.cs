using System.Collections.Generic;
using UnityEngine;

public class HighlightManager : MonoBehaviour
{
    public static HighlightManager Instance { get; private set; }

    [Header("UI Overlay Reference")]
    [SerializeField] private GameObject overlayPanel;
    [SerializeField] private RectTransform highlightBox;

    [Header("Animation Settings")]
    [SerializeField] private bool enablePulse = true;
    [SerializeField] private float pulseSpeed = 4f;
    [SerializeField] private float pulseScaleAmount = 0.08f;
    [SerializeField] private Vector2 boxPadding = new Vector2(10f, 10f);

    private static readonly Dictionary<string, HighlightTarget> registeredTargets = new Dictionary<string, HighlightTarget>();

    private HighlightTarget currentTarget;
    private Vector3 baseScale = Vector3.one;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if(highlightBox != null) baseScale = highlightBox.localScale;

        ClearHighlight();
    }

    public static void RegisterTarget(HighlightTarget target)
    {
        if(target == null || string.IsNullOrEmpty(target.TargetID)) return;

        if(registeredTargets.ContainsKey(target.TargetID))
        {
            registeredTargets[target.TargetID] = target;
        } 
        else
        {
            registeredTargets.Add(target.TargetID, target);
        }
    }

    public static void UnregisterTarget(HighlightTarget target)
    {
        if(target == null || string.IsNullOrEmpty(target.TargetID)) return;

        if(registeredTargets.ContainsKey(target.TargetID) && registeredTargets[target.TargetID] == target)
        {
            registeredTargets.Remove(target.TargetID);
        }
    }

    private void Update()
    {
        if(currentTarget != null && overlayPanel.activeSelf)
        {
            FollowTargetPosition();

            if(enablePulse && highlightBox != null)
            {
                float scaleOffset = Mathf.Sin(Time.time * pulseSpeed) * pulseScaleAmount;
                highlightBox.localScale = baseScale * (1f + scaleOffset);
            }
        }
    }

    public void Highlight(string targetID)
    {
        if(string.IsNullOrEmpty(targetID))
        {
            ClearHighlight();
            return;
        }

        if(registeredTargets.TryGetValue(targetID, out HighlightTarget target))
        {
            currentTarget = target;
            overlayPanel.SetActive(true);
            FollowTargetPosition();
        }
        else
        {
            ClearHighlight();
            Debug.Log($"[HighlightManager] Alvo de destaque '{targetID}' não foi encontrado na cena!");
        }
    }

    public void ClearHighlight()
    {
        currentTarget = null;
        if(overlayPanel != null) overlayPanel.SetActive(false);
        if(highlightBox != null) highlightBox.localScale = baseScale;
    }

    private void FollowTargetPosition()
    {
        if(currentTarget == null || currentTarget.RectTransform == null || highlightBox == null) return;

        highlightBox.position = currentTarget.RectTransform.position;

        Vector2 targetSize = currentTarget.RectTransform.rect.size;
        highlightBox.sizeDelta = targetSize + boxPadding;
    }
}
