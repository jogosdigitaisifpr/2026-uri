using UnityEngine;

public class Objective_LampCurrent : PhaseObjective
{
    [SerializeField] private float targetCurrent = 1f;
    [SerializeField] private float tolerance = 0.05f;
    [SerializeField] private int requiredLampsCount = 1;

    public override string GetDescription()
    {
        if(!string.IsNullOrEmpty(customDescription)) return customDescription;
        return requiredLampsCount == 1
        ? $"Conter 1 lâmpada com corrente de {targetCurrent:F2}A"
        : $"Conter {requiredLampsCount} lâmpadas com corrente de {targetCurrent:F2}A";
    }

    public override void Evaluate()
    {
        Lamp[] lamps = FindObjectsByType<Lamp>(FindObjectsSortMode.None);
        int validCount = 0;

        foreach(var lamp in lamps)
        {
            if(lamp != null && !lamp.isInInventory)
            {
                if(Mathf.Abs(lamp.Current - targetCurrent) <= tolerance) validCount++;
            }
        }

        UpdateState(validCount >= requiredLampsCount);
    }
}
