using UnityEngine;

public class Objective_MaxPower : PhaseObjective
{
    [SerializeField] private float targetNominalPower = 24f;
    [SerializeField] private float tolerance = 0.05f;
    [SerializeField] private int requiredLampsCount = 1;

    private void OnEnable()
    {
        ConfigureLampsPower();
        CircuitSolver.OnSimulationUpdated += Evaluate;
    }

    private void OnDisable()
    {
        CircuitSolver.OnSimulationUpdated -= Evaluate;
    }

    private void Start()
    {
        ConfigureLampsPower();
    }

    private void ConfigureLampsPower()
    {
        Lamp[] lamps = FindObjectsByType<Lamp>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach(var lamp in lamps)
        {
            if(lamp != null) lamp.SetNominalPower(targetNominalPower);
        }
    }

    public override string GetDescription()
    {
        if(!string.IsNullOrEmpty(customDescription)) return customDescription;
        return requiredLampsCount == 1 
        ? $"Conter 1 lâmpada em sua potência nominal ({targetNominalPower}W)"
        : $"Conter {requiredLampsCount} lâmpadas em suas potências nominais ({targetNominalPower}W)";
    }

    public override void Evaluate()
    {
        ConfigureLampsPower();

        Lamp[] lamps = FindObjectsByType<Lamp>(FindObjectsSortMode.None);
        int validMaxPowerCount = 0;
        bool hasOverloadedLamp = false;

        foreach(var lamp in lamps)
        {
            if(lamp != null && !lamp.isInInventory)
            {
                if(lamp.Power > (lamp.nominalPower + tolerance))
                {
                    hasOverloadedLamp = true;
                    break;
                }

                float powerDifference = Mathf.Abs(lamp.Power - lamp.nominalPower);
                if(powerDifference <= tolerance) validMaxPowerCount++;
            }
        }
        
        bool isCompleteState = !hasOverloadedLamp && (validMaxPowerCount >= requiredLampsCount);
        UpdateState(isCompleteState);
    }
}
