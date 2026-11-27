using System;
using Unity.VisualScripting;
using UnityEngine;

public class Objective_LampVoltage : PhaseObjective
{
    [SerializeField] private float targetVoltage = 5f;
    [SerializeField] private float tolerance = 0.05f;
    [SerializeField] private int requiredLampsCount = 1;

    public override string GetDescription()
    {
        if(!string.IsNullOrEmpty(customDescription)) return customDescription;
        return requiredLampsCount == 1 
        ? $"Conter 1 lâmpada com tensão de {targetVoltage:F1}V"
        : $"Conter {requiredLampsCount} lâmpadas com tensão de {targetVoltage:F2}V";
    }

    public override void Evaluate()
    {
        Lamp[] lamps = FindObjectsByType<Lamp>(FindObjectsSortMode.None);
        int validCount = 0;

        foreach(var lamp in lamps)
        {
            if(lamp != null && !lamp.isInInventory)
            {
                if(Mathf.Abs(lamp.Voltage - targetVoltage) <= tolerance) validCount++;
            }
        }
        UpdateState(validCount >= requiredLampsCount);
    }
}
