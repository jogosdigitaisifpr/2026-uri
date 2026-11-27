using System;
using System.Collections.Generic;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class ElectricalComponent : InputManager
{
    [SerializeField] private ComponentDefinition component;

    private Vector2 mouseDownPos;
    private float dragThreshold = 10f;
    private bool potentialDrag, isDragging;
    [NonSerialized] public static bool isAnyDragging;

    [NonSerialized] public bool isInInventory;
    private InventorySlot parentSlot;
    private Transform circuitLayer;

    [NonSerialized] public static Action OnAnyActionTriggered;
    [SerializeField] protected GameObject componentGroup;
    [SerializeField] private GameObject componentWire;
    [SerializeField] private GameObject setValuesPanel;
    [NonSerialized] public static bool isPanelActive;

    [NonSerialized] public static ElectricalComponent currentSelected;

    [SerializeField] private Transform poleA, poleB;
    [NonSerialized] public GameObject nodeA, nodeB;

    [SerializeField] protected bool isFixed = false;

    private GameObject startNode;
    [SerializeField] private RectTransform ghostItem;
    private float angleStep = 90f;
    private float minDistToRotate = 10f;
    private float maxDistance = 200.5f;

    private bool alignPoleB = false;
    private string connectionID;

    protected RectTransform rect;
    protected Vector2 startPos;
    protected Quaternion startRot;
    protected CanvasGroup canvasGroup;

    private Canvas canvas;

    protected GameObject rootInstance;
    [NonSerialized] public bool canBeDragged = true;

    protected virtual void Awake()
    {
        SetActions();

        Canvas[] allCanvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        foreach(Canvas c in allCanvases)
        {
            if(c.isRootCanvas)
            {
                canvas = c;
                break;
            }
        }

        InitComponents();

        rootInstance = transform.parent != null ? transform.parent.gameObject : gameObject;
    }

    protected virtual void OnEnable()
    {
        OnAnyActionTriggered += ClosePanel;
    }

    protected virtual void OnDisable()
    {
        OnAnyActionTriggered -= ClosePanel;
    }

    public void SetupAsInventoryItem(InventorySlot slot, Transform layer, GameObject rootObj)
    {
        isInInventory = true;
        parentSlot = slot;
        circuitLayer = layer;
        rootInstance = rootObj;
        
        if(componentWire != null) componentWire.SetActive(false);
    }

    public void SetDraggable(bool state)
    {
        canBeDragged = state;

        if(canvasGroup != null) canvasGroup.alpha = state ? 1f : 0.5f;
    }

    void Update()
    {
        if(Time.timeScale == 0f) return;

        Vector2 mousePos = pointAction.ReadValue<Vector2>();

        if(isDragging)
        {
            OnDrag(mousePos);

            if(!clickAction.IsPressed() || clickAction.WasReleasedThisFrame())
            {
                EndDrag();
                isDragging = false;
                isAnyDragging = false;
            }
            return;
        }

        if(clickAction.WasPressedThisFrame())
        {
            if(!isInInventory && isPanelActive && currentSelected != null)
            {
                bool isInsidePanel = IsPointerOverPanel(currentSelected.setValuesPanel, mousePos);
                bool isOnSelectedComp = currentSelected.IsMouseOverThis(mousePos);

                if(!isInsidePanel && !isOnSelectedComp) OnAnyActionTriggered?.Invoke();
            }

            if(IsMouseOverThis(mousePos))
            {
                if(isInInventory && !canBeDragged) return;

                mouseDownPos = mousePos;
                clickTime = Time.time;
                potentialDrag = true;
            }
        }

        if(clickAction.IsPressed() && potentialDrag && !isFixed)
        {
            float distanceMoved = Vector2.Distance(mouseDownPos, mousePos);

            if(distanceMoved > dragThreshold)
            {
                potentialDrag = false;
                isDragging = true;
                isAnyDragging = true;

                if(isInInventory)
                {
                    isInInventory = false;

                    rootInstance.transform.SetParent(circuitLayer, true);

                    if(parentSlot != null) parentSlot.OnComponentGrabbed();

                    ApplySorting();
                }

                BeginDrag();
            }
        }

        if(clickAction.WasReleasedThisFrame())
        {
            float duration = Time.time - clickTime;
            if(potentialDrag && duration < maxClickDuration) OnClick();
            potentialDrag = false;
        }
    }

    protected virtual void InitComponents()
    {
        rect = componentGroup.GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        startPos = rect.anchoredPosition;

        ApplySorting();
    }

    private void ApplySorting()
    {
        if(componentGroup != null) ConfigureSubCanvas(componentGroup, 2);
        if(componentWire != null) ConfigureSubCanvas(componentWire, 1);
    }

    private void ConfigureSubCanvas(GameObject target, int order)
    {
        if(target == null) return;

        Canvas targetCanvas = target.GetComponent<Canvas>();
        if(targetCanvas == null) targetCanvas = target.AddComponent<Canvas>();

        targetCanvas.overrideSorting = true;
        targetCanvas.sortingOrder = order;

        if(target.GetComponent<GraphicRaycaster>() == null) target.AddComponent<GraphicRaycaster>();
    }

    public void BeginDrag()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/pega_componente", transform.position);

        if(componentWire != null) componentWire.SetActive(false);
        ghostItem.gameObject.SetActive(true);
        OnAnyActionTriggered?.Invoke();

        if(connectionID != null)
        {
            RemoveConnection(connectionID);
            connectionID = null;
        } 

        nodeA = nodeB = null;

        canvasGroup.blocksRaycasts = false;

        CircuitSolver.OnCircuitChanged?.Invoke();
    }

    protected virtual void OnDrag(Vector2 mousePos)
    {
        RealPosition(mousePos);
        GhostPosition(mousePos);
    }

    public void EndDrag()
    {
        canvasGroup.blocksRaycasts = true;
        ghostItem.gameObject.SetActive(false);

        nodeA = DetectNodeAtPosition(poleA.position);
        nodeB = DetectNodeAtPosition(poleB.position);

        if(nodeA != null && nodeB != null && nodeA != nodeB)
        {
            string targetConnectionID = WireManager.GetID(nodeA.name, nodeB.name);

            if(!WireManager.globalConnections.ContainsKey(targetConnectionID))
            {
                connectionID = targetConnectionID;
                FMODUnity.RuntimeManager.PlayOneShot("event:/coloca_componente", transform.position);
                WireManager.globalConnections.Add(connectionID, gameObject);
                if(componentWire != null)
                {
                    componentWire.SetActive(true);
                    ApplySorting();
                } 
            }
            else ResetPosition();
        }
        else ResetPosition();

        if(ghostItem != null) ghostItem.localPosition = Vector3.zero;

        CircuitSolver.OnCircuitChanged?.Invoke();
    }

    private void ResetPosition()
    {
        if(componentWire != null) componentWire.SetActive(false);
        if(connectionID != null) RemoveConnection(connectionID);

        if(InventoryManager.Instance != null && component != null)
        {
            InventoryManager.Instance.ReturnItem(component);
        }

        CircuitSolver.OnCircuitChanged?.Invoke();
        Destroy(rootInstance);
    }

    private void RealPosition(Vector2 mousePos)
    {   
        GameObject closestNode = GetClosestNode(mousePos);

        if(closestNode != null)
        {
            startNode = closestNode;
            
            AutoRotation(startNode.transform.position, mousePos);

            Transform targetPole = alignPoleB ? poleB : poleA;
            Vector3 offset = transform.position - targetPole.position;
            componentGroup.transform.position = startNode.transform.position + offset;
        }
        else
        {
            componentGroup.transform.position = mousePos;
            startNode = null;
        }
    }

    private void GhostPosition(Vector2 mousePos)
    {
        if(ghostItem != null) ghostItem.position = mousePos;
    }

    private void AutoRotation(Vector2 origin, Vector2 mousePos)
    {
        Vector2 direction = mousePos - origin;

        if(direction.magnitude < minDistToRotate) return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float snappedAngle = Mathf.Round(angle / angleStep) * angleStep;

        if(Mathf.Abs(snappedAngle) == 180f)
        {
            snappedAngle = 0f;
            alignPoleB = true;
        } 
        else alignPoleB = false;

        transform.rotation = Quaternion.Euler(0, 0, snappedAngle);
    }

    private GameObject GetClosestNode(Vector3 position)
    {
        GameObject closest = null;
        float closestDistance = Mathf.Infinity;

        foreach(var nodeEntry in WireManager.allNodes)
        {
            float distance = Vector2.Distance(position, nodeEntry.Value.transform.position);
            distance /= canvas.scaleFactor;

            if(distance < closestDistance)
            {
                closestDistance = distance;
                closest = nodeEntry.Value;
            }
        }

        return (closestDistance < maxDistance) ? closest : null; // Detecta se entrou na área da grid
    }

    private GameObject DetectNodeAtPosition(Vector3 worldPos)
    {
        PointerEventData tipsData = new PointerEventData(EventSystem.current);
        tipsData.position = RectTransformUtility.WorldToScreenPoint(null, worldPos);

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(tipsData, results);

        foreach(var result in results)
        {
            if(result.gameObject.CompareTag("Node"))
            {
                return result.gameObject;
            }
        }

        return null;
    }

    private void RemoveConnection(string id)
    {
        if(WireManager.globalConnections.ContainsKey(id))
        {
            WireManager.globalConnections.Remove(id);
        }
    }

    protected virtual void OnClick()
    {
        if(isInInventory || setValuesPanel == null) return;

        bool targetState = !setValuesPanel.activeSelf;

        if(targetState)
        {
            OnAnyActionTriggered?.Invoke();
            currentSelected = this;
            setValuesPanel.SetActive(true);

            if(setValuesPanel != null) ConfigureSubCanvas(setValuesPanel, 5);

            isPanelActive = true;
            CircuitSolver.OnSimulationUpdated?.Invoke();
        }
        else ClosePanel();
    }

    private void ClosePanel()
    {
        if(setValuesPanel == null) return;
        
        setValuesPanel.SetActive(false);
        isPanelActive = false;

        if(currentSelected == this)
        {
            currentSelected = null;
            CircuitSolver.OnSimulationUpdated?.Invoke();
        }
    }

    private static bool IsPointerOverPanel(GameObject panel, Vector2 mousePos)
    {
        if(panel == null || !panel.activeSelf) return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current) { position = mousePos };
        List<RaycastResult> results = new List<RaycastResult>();

        if(EventSystem.current != null)
        {
            EventSystem.current.RaycastAll(eventData, results);
            foreach(var result in results)
            {
                if(result.gameObject == panel || result.gameObject.transform.IsChildOf(panel.transform))
                {
                    return true;
                }
            }
        }

        RectTransform rectTransform = panel.GetComponent<RectTransform>();
        if(rectTransform != null)
        {
            Canvas parentCanvas = panel.GetComponent<Canvas>();
            Camera cam = (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay) ? parentCanvas.worldCamera : null;
            if(RectTransformUtility.RectangleContainsScreenPoint(rectTransform, mousePos, cam))
            {
                return true;
            }
        }

        return false;
    }
}