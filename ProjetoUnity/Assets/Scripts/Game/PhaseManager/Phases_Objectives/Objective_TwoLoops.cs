using System.Collections.Generic;
using UnityEngine;

public class Objective_TwoLoops : PhaseObjective
{
    public override string GetDescription()
    {
        if(!string.IsNullOrEmpty(customDescription)) return customDescription;
        return "Acender uma lâmpada em um circuito com duas malhas";
    }

    private void OnEnable()
    {
        CircuitSolver.OnSimulationUpdated += Evaluate;
    }

    private void OnDisable()
    {
        CircuitSolver.OnSimulationUpdated -= Evaluate;
    }

    public override void Evaluate()
    {
        bool isCompleteState = CheckTwoLoopsAndLamp();
        UpdateState(isCompleteState);
    }

    private bool CheckTwoLoopsAndLamp()
    {
        if(CircuitSolver.instance == null) return false;
        if(!CircuitSolver.instance.isCircuitClosed || CircuitSolver.instance.shortCircuit) return false;

        bool hasPoweredLamp = false;

        Lamp[] lamps = FindObjectsByType<Lamp>(FindObjectsSortMode.None);
        foreach(var lamp in lamps)
        {
            if(lamp != null && !lamp.isInInventory && lamp.Power > 0.1f)
            {
                hasPoweredLamp = true;
                break;
            }
        }

        if(!hasPoweredLamp) return false;

        HashSet<GameObject> activeNodes = new HashSet<GameObject>();
        int activeEdges = 0;

        foreach(var kvp in CircuitSolver.instance.connectionCurrents)
        {
            if(kvp.Value > 0.001f)
            {
                activeEdges++;

                string[] parts = kvp.Key.Split('-');
                if(parts.Length >= 2)
                {
                    WireManager.allNodes.TryGetValue(parts[0], out GameObject nodeA);
                    WireManager.allNodes.TryGetValue(parts[1], out GameObject nodeB);

                    if(nodeA != null) activeNodes.Add(nodeA);
                    if(nodeA != null) activeNodes.Add(nodeB);
                }
            }
        }

        int nodesCount = activeNodes.Count;

        if(nodesCount == 0 || activeEdges == 0) return false;

        int independentLoops = activeEdges - nodesCount + 1;

        return independentLoops >= 2;
    }
}
