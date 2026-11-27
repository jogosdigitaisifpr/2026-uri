using System;
using TMPro;
using UnityEngine;

public class VoltageSource : ElectricalComponent
{
    [NonSerialized] public float voltage = 10f;
    [SerializeField] private TMP_Text voltageText;

    private void Start()
    {
        voltageText.text = $"{voltage}V";
        CircuitSolver.RegisterSource(this);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if(CircuitSolver.instance != null) CircuitSolver.RegisterSource(this); // Registro dinâmico
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        CircuitSolver.UnregisterSource(this); // Saída dinâmica
    }

    public void ChangeVoltage(float amount)
    {
        voltage += amount;

        if(voltage < 0) voltage = 0;

        voltageText.text = $"{voltage}V";

        CircuitSolver.OnCircuitChanged?.Invoke();
    }
}
