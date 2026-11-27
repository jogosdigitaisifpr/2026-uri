using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using FMODUnity;

public class WireManager : InputManager
{
    [SerializeField] private GameObject wirePrefab;
    private float wireTickness = 50f;
    private float maxDistance = 200.5f;
    private float angleStep = 90f;
    [SerializeField] private Transform wireLayer;

    private List<GameObject> pathNodes = new List<GameObject>(); // Nós na sequência atual
    private List<RectTransform> activeWires = new List<RectTransform>(); // Rect dos fios desenhados
    public static Dictionary<string, GameObject> globalConnections = new Dictionary<string, GameObject>();
    public static Dictionary<string, GameObject> allNodes = new Dictionary<string, GameObject>();

    private RectTransform wireOnDrag;
    private bool isDragging;

    private Canvas canvas;

    [SerializeField] private StudioEventEmitter conexaoFiosEmitter;

    void Awake()
    {
        base.SetActions();

        canvas = GetComponent<Canvas>();

        globalConnections.Clear();
        allNodes.Clear();

        GameObject[] nodes = GameObject.FindGameObjectsWithTag("Node");

        foreach(GameObject node in nodes)
        {
            if(!allNodes.ContainsKey(node.name)) allNodes.Add(node.name, node);
        }
    }

    void OnDestroy() // Evita informações esáticas passarem de uma fase para outra
    {
        globalConnections.Clear();
        allNodes.Clear();
    }

    void Update()
    {
        if(Time.timeScale == 0f) return;
        
        if(ElectricalComponent.isAnyDragging || ElectricalComponent.isPanelActive || DraggableTool.isAnyDragging || GatoWattManager.Instance.gatoWattActive)
        {
            if(wireOnDrag != null)
            {
                Destroy(wireOnDrag.gameObject);
                wireOnDrag = null;
                pathNodes.Clear();
            }
            return; 
        }

        Vector2 mousePos = pointAction.ReadValue<Vector2>();

        if(clickAction.WasPressedThisFrame()) BegingDrag(mousePos);

        if(isDragging) OnDrag(mousePos);

        if(clickAction.WasReleasedThisFrame()) EndDrag();
    }

    public void BegingDrag(Vector2 mousePos)
    {
        GameObject hoveredNode = GetNodeAtPosition(mousePos);

        if(hoveredNode != null)
        {
            isDragging = true;
            StartNewPath(hoveredNode);
        }
    }

    public void OnDrag(Vector2 mousePos)
    {
        if(pathNodes.Count == 0) return;

        GameObject hoveredNode = GetNodeAtPosition(mousePos);

        if(hoveredNode != null)
        {
            GameObject lastNode = pathNodes[pathNodes.Count - 1];

            if(hoveredNode != lastNode)
            {
                float distance = Vector2.Distance(lastNode.transform.position, hoveredNode.transform.position);

                distance /= canvas.scaleFactor;
                
                if(distance <= maxDistance)
                {
                    string connectionID = GetID(lastNode.name, hoveredNode.name);
                    TryCreateWire(lastNode, hoveredNode, connectionID);
                }
            }
        }

        UpdateWire(mousePos);
    }

    public void EndDrag()
    {
        isDragging = false;

        if(wireOnDrag != null)
        {
            Destroy(wireOnDrag.gameObject);
            wireOnDrag = null;
        }

        pathNodes.Clear();
    }

    private void StartNewPath(GameObject hoveredNode)
    {
        pathNodes.Add(hoveredNode);
        CreateWire();
    }

    private void TryCreateWire(GameObject lastNode, GameObject hoveredNode, string connectionID)
    {
        if(globalConnections.ContainsKey(connectionID)) // Se a conexão já existe, é removida
        {
            GameObject component = globalConnections[connectionID];

            if(component.GetComponent<ElectricalComponent>() != null) return; // Remove apenas fios

            RemoveWire(connectionID);
            pathNodes.Add(hoveredNode);
        }
        else // Se não, é criada
        {
            ConnectWire(lastNode, hoveredNode, connectionID);
        }
    }

    private void ConnectWire(GameObject lastNode, GameObject hoveredNode, string connectionID)
    {
        DrawWire(lastNode.transform.position, hoveredNode.transform.position);

        if (conexaoFiosEmitter != null)
        {
            conexaoFiosEmitter.Play();
        }

        activeWires.Add(wireOnDrag);
        globalConnections.Add(connectionID, wireOnDrag.gameObject);

        CircuitSolver.OnCircuitChanged?.Invoke();

        pathNodes.Add(hoveredNode);

        CreateWire();
    }

    private void RemoveWire(string connectionID)
    {
        if(globalConnections.TryGetValue(connectionID, out GameObject wireObj))
        {
            Destroy(wireObj);
            globalConnections.Remove(connectionID);

            RectTransform wireRect = wireObj.GetComponent<RectTransform>();

            if(wireRect != null && activeWires.Contains(wireRect)) activeWires.Remove(wireRect);

            CircuitSolver.OnCircuitChanged?.Invoke();
        }
    }

    private void CreateWire()
    {
        GameObject wire = Instantiate(wirePrefab, canvas.transform);
        wire.transform.SetParent(wireLayer);
        wireOnDrag = wire.GetComponent<RectTransform>();
    }

    private void UpdateWire(Vector2 mousePos)
    {
        if(wireOnDrag == null) return;

        Vector2 lastNodePos = pathNodes[pathNodes.Count - 1].transform.position;
        Vector2 hoveredNodePos = mousePos;

        DrawWire(lastNodePos, hoveredNodePos);
    }

    private void DrawWire(Vector2 lastNodePos, Vector2 hoveredNodePos)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, lastNodePos, null, out Vector2 startPos);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, hoveredNodePos, null, out Vector2 targetPos);

        if(startPos == null || targetPos == null) return;

        Vector2 direction = targetPos - startPos;

        if(direction.x < 0 || direction.y < 0) wireOnDrag.localScale = new Vector3(1, -1, 1);
        else wireOnDrag.localScale = new Vector3(1, 1, 1);

        wireOnDrag.anchoredPosition = startPos;
        if(direction.magnitude <= maxDistance) wireOnDrag.sizeDelta = new Vector2(direction.magnitude, wireTickness);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float snappedAngle = Mathf.Round(angle / angleStep) * angleStep;
        wireOnDrag.rotation = Quaternion.Euler(0, 0, snappedAngle); // Gruda o fio em ângulos múltiplos de 'angleStep'
    }

    private GameObject GetNodeAtPosition(Vector2 mousePos)
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = mousePos;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach(var result in results)
        {
            if(result.gameObject.CompareTag("Node")) return result.gameObject;
        }

        return null;
    }

    public static string GetID(string nodeA, string nodeB)
    {
        return string.Compare(nodeA, nodeB) < 0 ? nodeA + "-" + nodeB : nodeB + "-" + nodeA;
    }
}
