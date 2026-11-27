using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class PhaseObjective : MonoBehaviour
{
    [Header("Objectives Settings")]
    [SerializeField] protected string customDescription;
    public bool isRequiredForCompletion = true;

    public bool isCompleted { get; protected set; }

    public Action<PhaseObjective, bool> OnObjectiveStateChanged;

    public abstract void Evaluate();

    public virtual string GetDescription()
    {
        if(!string.IsNullOrEmpty(customDescription)) return customDescription;
        return "Objetivo da Fase";
    }

    protected void UpdateState(bool newState)
    {
        if(isCompleted != newState)
        {
            isCompleted = newState;
            OnObjectiveStateChanged?.Invoke(this, isCompleted);
        }
    }

    protected bool PathContainsComponent(List<GameObject> path, ElectricalComponent component)
    {
        if(component == null || path == null) return false;

        for(int i = 0; i < path.Count - 1; i++)
        {
            string id = WireManager.GetID(path[i].name, path[i + 1].name);
            if(WireManager.globalConnections.TryGetValue(id, out GameObject obj))
            {
                if(obj == component.gameObject) return true;
            }
        }

        return false;
    }
}
