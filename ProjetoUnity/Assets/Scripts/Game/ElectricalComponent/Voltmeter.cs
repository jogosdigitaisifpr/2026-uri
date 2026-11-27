using UnityEngine;
using TMPro;

public class Voltmeter : ElectricalComponent, IElectricalLoad
{
    [SerializeField] private TMP_Text displayVoltageText;

    private float internalResistance = 1000000f;

    void Start()
    {
        CircuitSolver.RegisterLoad(this);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if(CircuitSolver.instance != null) CircuitSolver.RegisterLoad(this);
        CircuitSolver.OnSimulationUpdated += UpdateDisplay;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        CircuitSolver.UnregisterLoad(this);
        CircuitSolver.OnSimulationUpdated -= UpdateDisplay;
    }

    public float GetResistance() => internalResistance;
    public GameObject GetNodeA() => nodeA;
    public GameObject GetNodeB() => nodeB;
    public void SetPowerState(bool state) { }
    public void UpdatePowerValue(float calculatedPower) { }

    private void UpdateDisplay()
    {
        if(displayVoltageText == null) return;

        if(!isInInventory && nodeA != null && nodeB != null && CircuitSolver.instance != null)
        {
            float vA = 0f;
            float vB = 0f;

            bool hasVA = CircuitSolver.instance.nodeVoltages.TryGetValue(nodeA, out vA);
            bool hasVB = CircuitSolver.instance.nodeVoltages.TryGetValue(nodeB, out vB);

            if(hasVA || hasVB)
            {
                float ddp = Mathf.Abs(vA - vB);
                displayVoltageText.text = $"{ddp:F2} V";
                return;
            }
        }
        
        displayVoltageText.text = "0.00 V";
    }
}
