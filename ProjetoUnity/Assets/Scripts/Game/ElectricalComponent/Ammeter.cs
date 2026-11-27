using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Ammeter : ElectricalComponent
{
    [SerializeField] private TMP_Text displayCurrentText;

    protected override void OnEnable()
    {
        base.OnEnable();
        CircuitSolver.OnSimulationUpdated += UpdateDisplay;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        CircuitSolver.OnSimulationUpdated -= UpdateDisplay;
    }

    private void UpdateDisplay()
    {
        if(displayCurrentText == null) return;

        if(!isInInventory && nodeA != null && nodeB != null && CircuitSolver.instance != null)
        {
            string connectionID = WireManager.GetID(nodeA.name, nodeB.name);

            if(CircuitSolver.instance.connectionCurrents.TryGetValue(connectionID, out float current))
            {
                displayCurrentText.text = $"{current:F2} A";
                return;
            }
        }

        displayCurrentText.text = "0.00 A";
    }
}
