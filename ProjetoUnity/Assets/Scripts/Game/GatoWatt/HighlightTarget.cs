using UnityEngine;

[DisallowMultipleComponent]
public class HighlightTarget : MonoBehaviour
{   
    public string TargetID => gameObject.name;

    public RectTransform RectTransform { get; private set; }

    private void Awake()
    {
        RectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        HighlightManager.RegisterTarget(this);
    }

    private void OnDisable()
    {
        HighlightManager.UnregisterTarget(this);
    }
}
