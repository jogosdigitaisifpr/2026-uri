using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableTool : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [NonSerialized] public static bool isAnyDragging;

    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    void Awake() 
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData) 
    {
        canvasGroup.blocksRaycasts = false;
        isAnyDragging = true;
    }

    public void OnDrag(PointerEventData eventData) 
    {
        if(Time.timeScale == 0f) return;
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData) 
    {
        canvasGroup.blocksRaycasts = true;
        isAnyDragging = false;
    }
}