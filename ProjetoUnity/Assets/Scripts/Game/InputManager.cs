using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class InputManager : MonoBehaviour
{
    [SerializeField] protected InputActionAsset inputActions;

    [HideInInspector] protected InputAction clickAction;
    [HideInInspector] protected InputAction pointAction;

    [HideInInspector] protected float clickTime;
    [HideInInspector] protected float maxClickDuration = 0.2f;

    private void OnEnable()
    {
        inputActions.FindActionMap("UI").Enable();
    }

    private void OnDisable()
    {
        inputActions.FindActionMap("UI").Disable();
    }

    protected void SetActions()
    {
        var actionMap = inputActions.FindActionMap("UI");
        clickAction = actionMap.FindAction("Click");
        pointAction = actionMap.FindAction("Point");
    }

    protected bool IsMouseOverThis(Vector2 mousePos)
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = mousePos;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        if(results.Count > 0 && results[0].gameObject == gameObject) return true;

        return false;
    }
}
