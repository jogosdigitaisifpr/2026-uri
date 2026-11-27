using System.Collections.Generic;
using UnityEngine;

public class Objective_ParallelLamps : PhaseObjective
{
    public override string GetDescription()
    {
        if(!string.IsNullOrEmpty(customDescription)) return customDescription;
        return "Acender 2 lâmpadas em paralelo";
    }

    public override void Evaluate()
    {
        if(CircuitSolver.instance == null)
        {
            UpdateState(false);
            return;
        }

        Lamp[] allLamps = FindObjectsByType<Lamp>(FindObjectsSortMode.None);
        List<Lamp> activeLamps = new List<Lamp>();

        foreach(var lamp in allLamps)
        {
            if(lamp != null && !lamp.isInInventory && (lamp.Power / lamp.nominalPower) >= 0.05f) activeLamps.Add(lamp);
        }

        if(activeLamps.Count < 2)
        {
            UpdateState(false);
            return;
        }

        var sources = CircuitSolver.instance.GetConnectedSources();
        if(sources.Count == 0)
        {
            UpdateState(false);
            return;
        } 

        bool hasParallelPair = false;

        for(int i = 0; i < activeLamps.Count; i++)
        {
            for(int j = i + 1; j < activeLamps.Count; j++)
            {
                Lamp lamp1 = activeLamps[i];
                Lamp lamp2 = activeLamps[j];

                bool foundOnlyLamp1 = false;
                bool foundOnlyLamp2 = false;
                bool foundTogether = false;

                foreach(var source in sources)
                {
                    var validPaths = CircuitSolver.instance.FindAllPaths(source.nodeA, source.nodeB, false, source);

                    foreach(var path in validPaths)
                    {
                        bool hasLamp1 = PathContainsComponent(path, lamp1);
                        bool hasLamp2 = PathContainsComponent(path, lamp2);

                        if(hasLamp1 && hasLamp2) foundTogether = true;
                        if(hasLamp1 && !hasLamp2) foundOnlyLamp1 = true;
                        if(!hasLamp1 && hasLamp2) foundOnlyLamp2 = true;
                    }
                }

                if(foundOnlyLamp1 && foundOnlyLamp2 && !foundTogether)
                {
                    hasParallelPair = true;
                    break;
                }
            }
            if(hasParallelPair) break;
        }

        UpdateState(hasParallelPair);
    }
}
