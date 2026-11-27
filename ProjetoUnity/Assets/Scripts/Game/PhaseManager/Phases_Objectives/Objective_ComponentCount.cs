using System.Collections.Generic;
using UnityEngine;

public class Objective_ComponentCount : PhaseObjective
{
    public enum TargetComponentType
    {
        Lamp,
        Switch,
        VoltageSource,
        Resistor
    }

    [SerializeField] private TargetComponentType componentType = TargetComponentType.Lamp;
    [SerializeField] private int requiredCount = 1;
    [SerializeField] private bool exactMatch = false;

    public override string GetDescription()
    {
        if(!string.IsNullOrEmpty(customDescription)) return customDescription;

        string nameStr = GetTypeNameFormatted(componentType, requiredCount);

        if(exactMatch)
        {
            return $"Conter exatamente {requiredCount} {nameStr}";
        }

        return $"Conter ao menos {requiredCount} {nameStr}";
    }

    public override void Evaluate()
    {
        int count = CountComponentsInCircuit();

        bool isCompleteState = exactMatch ? (count == requiredCount) : (count >= requiredCount);

        UpdateState(isCompleteState);
    }

    private int CountComponentsInCircuit()
    {
        HashSet<GameObject> countedObjects = new HashSet<GameObject>();

        ElectricalComponent[] allComponents = FindObjectsByType<ElectricalComponent>(FindObjectsSortMode.None);

        foreach(var comp in allComponents)
        {
            if(comp == null || comp.isInInventory) continue;

            GameObject rootObject = comp.gameObject;
            if(countedObjects.Contains(rootObject)) continue;

            if(IsMatchingType(rootObject) && IsComponentInCircuit(comp)) countedObjects.Add(rootObject);
        }

        return countedObjects.Count;
    }

    private bool IsComponentInCircuit(ElectricalComponent comp)
    {
        if(comp == null || comp.isInInventory) return false;
        if(!GetCompNodes(comp, out GameObject nodeA, out GameObject nodeB)) return false;
        if(nodeA == null || nodeB == null || nodeA == nodeB) return false;

        bool formsLoop = HasPathExcludingComponent(nodeA, nodeB, comp.gameObject);
        if(!formsLoop) return false;

        bool isPowered = IsIslandConnectedToVoltageSource(nodeA);
        if(!isPowered) return false;

        return true;
    }

    private bool HasPathExcludingComponent(GameObject startNode, GameObject endNode, GameObject excludeComp)
    {
        HashSet<string> visited = new HashSet<string>();
        Queue<string> queue = new Queue<string>();

        queue.Enqueue(startNode.name);
        visited.Add(startNode.name);

        while(queue.Count > 0)
        {
            string current = queue.Dequeue();

            foreach(var kvp in WireManager.globalConnections)
            {
                if(kvp.Value == excludeComp) continue;

                string[] parts = kvp.Key.Split('-');
                if(parts.Length < 2) continue;

                string neighbor = null;
                if(parts[0] == current) neighbor = parts[1];
                else if(parts[1] == current) neighbor = parts[0];

                if(neighbor != null)
                {
                    if(neighbor == endNode.name) return true;

                    if(!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }
        return false;
    }

    private bool IsIslandConnectedToVoltageSource(GameObject startNode)
    {
        HashSet<string> visited = new HashSet<string>();
        Queue<string> queue = new Queue<string>();;

        queue.Enqueue(startNode.name);
        visited.Add(startNode.name);

        while(queue.Count > 0)
        {
            string current = queue.Dequeue();

            foreach(var kvp in WireManager.globalConnections)
            {
                string[] parts = kvp.Key.Split('-');
                if(parts.Length < 2) continue;

                string neighbor = null;
                if(parts[0] == current) neighbor = parts[1];
                else if(parts[1] == current) neighbor = parts[0];

                if(neighbor != null)
                {
                    if(!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }

        VoltageSource[] sources = FindObjectsByType<VoltageSource>(FindObjectsSortMode.None);
        foreach(var source in sources)
        {
            if(source == null || source.isInInventory) continue;
            if(source.nodeA != null && visited.Contains(source.nodeA.name)) return true;
            if(source.nodeB != null && visited.Contains(source.nodeB.name)) return true;
        }

        return false;
    }

    private bool GetCompNodes(ElectricalComponent comp, out GameObject nodeA, out GameObject nodeB)
    {
        nodeA = comp.nodeA;
        nodeB = comp.nodeB;

        if(comp is IElectricalLoad load)
        {
            if(nodeA == null) nodeA = load.GetNodeA();
            if(nodeB == null) nodeB = load.GetNodeB();
        }

        return nodeA != null && nodeB != null;
    }

    private bool IsMatchingType(GameObject go)
    {
        switch(componentType)
        {
            case TargetComponentType.Lamp:
                return go.GetComponent<Lamp>() != null;

            case TargetComponentType.Switch:
                return go.GetComponent<Switch>() != null || go.GetComponent<ISwitchControl>() != null;

            case TargetComponentType.VoltageSource:
                return go.GetComponent<VoltageSource>() != null;

            case TargetComponentType.Resistor:
                IElectricalLoad load = go.GetComponent<IElectricalLoad>();
                return go.GetComponent<Resistor>() != null || (go.GetComponent<IElectricalLoad>() != null && go.GetComponent<Lamp>() == null);

            default:
                return false;
        }
    }

    private string GetTypeNameFormatted(TargetComponentType type, int amount)
    {
        switch(type)
        {
            case TargetComponentType.Lamp:
                return amount == 1 ? "lâmpada" : "lâmpadas";

            case TargetComponentType.Switch:
                return amount == 1 ? "interruptor" : "interruptores";

            case TargetComponentType.VoltageSource:
                return amount == 1 ? "fonte de tensão" : "fontes de tensão";

            case TargetComponentType.Resistor:
                return amount == 1 ? "resistor" : "resistores";

            default:
                return "componente";
        }
    }
}
