using UnityEngine;

public class Objective_LampOn : PhaseObjective
{
    [SerializeField] private int requiredPoweredLamps = 1;

    public override string GetDescription()
    {
        if(!string.IsNullOrEmpty(customDescription)) return customDescription;
        return requiredPoweredLamps == 1 ? "Conter 1 lâmpada acesa" : "Conter {requiredPoweredLamps} lâmpadas acesas";
    }

    public override void Evaluate()
    {
        Lamp[] lamps = FindObjectsByType<Lamp>(FindObjectsSortMode.None);
        int poweredCount = 0;

        foreach(var lamp in lamps)
        {
            if(lamp != null && (lamp.Power / lamp.nominalPower) >= 0.05f) poweredCount++;
        }

        UpdateState(poweredCount >= requiredPoweredLamps);
    }
}
