using System.Collections.Generic;
using UnityEngine;

public class Objective_SeriesSources : PhaseObjective
{
    [SerializeField] private int requiredSourcesCount = 2;

    private void OnEnable()
    {
        CircuitSolver.OnSimulationUpdated += Evaluate;
    }

    private void OnDisable()
    {
        CircuitSolver.OnSimulationUpdated -= Evaluate;
    }

    public override string GetDescription()
    {
        if(!string.IsNullOrEmpty(customDescription)) return customDescription;
        return $"Ligar {requiredSourcesCount} fontes de tensão em série";
    }

    public override void Evaluate()
    {
        bool isCompleteState = CheckSourcesInSeries();
        UpdateState(isCompleteState);
    }

    private bool CheckSourcesInSeries()
    {
        if(CircuitSolver.instance == null) return false;
        if(!CircuitSolver.instance.isCircuitClosed || CircuitSolver.instance.shortCircuit) return false;

        List<VoltageSource> sources = CircuitSolver.instance.GetConnectedSources();
        if(sources.Count < requiredSourcesCount) return false;

        HashSet<VoltageSource> inSeriesSources = new HashSet<VoltageSource>();

        for(int i = 0; i < sources.Count; i++)
        {
            for(int j = i + 1; j < sources.Count; j++)
            {
                var s1 = sources[i];
                var s2 = sources[j];

                if(AreSourcesInSeries(s1, s2))
                {
                    inSeriesSources.Add(s1);
                    inSeriesSources.Add(s2);
                }
            }
        }
        
        return inSeriesSources.Count >= requiredSourcesCount;
    }

    private bool AreSourcesInSeries(VoltageSource s1, VoltageSource s2)
    {
        if(s1 == null || s2 == null || s1.isInInventory || s2.isInInventory) return false;
        if(s1.nodeA == null || s1.nodeB == null || s2.nodeA == null || s2.nodeB == null) return false;

        string id1 = WireManager.GetID(s1.nodeA.name, s1.nodeB.name);
        string id2 = WireManager.GetID(s2.nodeA.name, s2.nodeB.name);

        if(!CircuitSolver.instance.connectionCurrents.TryGetValue(id1, out float i1) || i1 <= 0.001f) return false;
        if(!CircuitSolver.instance.connectionCurrents.TryGetValue(id2, out float i2) || i2 <= 0.001f) return false;

        bool a1_a2 = AreNodesWireConnected(s1.nodeA, s2.nodeA);
        bool a1_b2 = AreNodesWireConnected(s1.nodeA, s2.nodeB);
        bool b1_a2 = AreNodesWireConnected(s1.nodeB, s2.nodeA);
        bool b1_b2 = AreNodesWireConnected(s1.nodeB, s2.nodeB);

        int sharedJunctions = (a1_a2 ? 1 : 0) + (a1_b2 ? 1 : 0) + (b1_a2 ? 1 : 0) + (b1_b2 ? 1 : 0);

        if(sharedJunctions != 1) return false;

        if(Mathf.Abs(i1 - i2) > 0.05f) return false;;

        return true;
    }

    private bool AreNodesWireConnected(GameObject start, GameObject end)
    {
        if(start == null || end == null) return false;
        if(start == end) return true;

        HashSet<GameObject> visited = new HashSet<GameObject>();
        Queue<GameObject> queue = new Queue<GameObject>();

        queue.Enqueue(start);
        visited.Add(start);

        while(queue.Count > 0)
        {
            GameObject current = queue.Dequeue();
            if(current == end) return true;

            if(WireManager.globalConnections == null) continue;

            foreach(var kvp in WireManager.globalConnections)
            {
                GameObject comp = kvp.Value;

                if(comp != null && (comp.GetComponent<IElectricalLoad>() != null || comp.GetComponent<VoltageSource>() != null))
                {
                    continue;
                }

                ISwitchControl sw = comp != null ? comp.GetComponent<ISwitchControl>() : null;
                if(sw != null && !sw.IsClosed) continue;

                string[] parts = kvp.Key.Split('-');
                if(parts.Length < 2) continue;

                if(parts[0] == current.name)
                {
                    if(WireManager.allNodes.TryGetValue(parts[1], out GameObject neighbor) && neighbor != null)
                    {
                        if(visited.Add(neighbor)) queue.Enqueue(neighbor);
                    }
                }
                else if(parts[1] == current.name)
                {
                    if(WireManager.allNodes.TryGetValue(parts[0], out GameObject neighbor) && neighbor != null)
                    {
                        if(visited.Add(neighbor)) queue.Enqueue(neighbor);
                    }
                }
            }
        }

        return false;
    }
}
