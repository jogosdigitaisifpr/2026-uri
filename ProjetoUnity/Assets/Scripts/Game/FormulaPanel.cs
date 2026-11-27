using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FormulaPanel : MonoBehaviour
{
    public enum FormulaType { Power_IU, Power_RI2, Power_U2R }

    [Header("Phase Settings")]
    [SerializeField] private FormulaType activeFormula = FormulaType.Power_IU;

    [Header("UI Elements")]
    [SerializeField] private GameObject contentPanel;
    [SerializeField] private TMP_Text formulaTitleText;
    [SerializeField] private TMP_Text formulaValuesText;
    [SerializeField] private Button toggleButton;

    private void Awake()
    {
        if(toggleButton != null) toggleButton.onClick.AddListener(TogglePanel);
    }

    private void Start()
    {
        RefreshFormulaData();
    }

    private void OnEnable()
    {
        CircuitSolver.OnSimulationUpdated += RefreshFormulaData;
    }

    private void OnDisable()
    {
        CircuitSolver.OnSimulationUpdated -= RefreshFormulaData;
    }

    public void TogglePanel()
    {
        if(contentPanel != null) contentPanel.SetActive(!contentPanel.activeSelf);
    }

    public void SetFormulaType(FormulaType newFormulaType)
    {
        activeFormula = newFormulaType;
        RefreshFormulaData();
    }

    private void RefreshFormulaData()
    {
        if(CircuitSolver.instance == null || formulaValuesText == null || formulaTitleText == null) return;

        float currentI = CircuitSolver.instance.currentA;
        float voltageU = 0f;
        float powerP = 0f;
        float resistanceR = 0f;
        bool isIndividual = false;

        ElectricalComponent selectedComp = ElectricalComponent.currentSelected;
        IElectricalLoad selectedLoad = selectedComp != null ? selectedComp.GetComponent<IElectricalLoad>() : null;

        if(selectedComp != null && selectedLoad != null && selectedComp.nodeA != null && selectedComp.nodeB != null)
        {
            string connectionID = WireManager.GetID(selectedComp.nodeA.name, selectedComp.nodeB.name);
            if(WireManager.globalConnections.ContainsKey(connectionID))
            {
                isIndividual = true;
                CircuitSolver.instance.connectionCurrents.TryGetValue(connectionID, out currentI);

                resistanceR = selectedLoad.GetResistance();
                voltageU = resistanceR * currentI; // U = R * i
                powerP = resistanceR * currentI * currentI; // P = R * i²
            }
        }

        if(!isIndividual)
        {
            currentI = CircuitSolver.instance.currentA;

            List<VoltageSource> sources = CircuitSolver.instance.GetConnectedSources();
            if(sources != null && sources.Count > 0 && sources[0] != null) voltageU = sources[0].voltage;

            powerP = currentI * voltageU; // P = i * U
            resistanceR = (currentI > 0f) ? (voltageU / currentI) : 0f;
        }

        string titleContext = isIndividual ? "Componente" : "Total";

        switch(activeFormula)
        {
            case FormulaType.Power_IU:
                formulaTitleText.text = $"P = i × U ({titleContext})";
                formulaValuesText.text = $"{powerP:F1} = {currentI:F1} × {voltageU:F1}";
                break;

            case FormulaType.Power_RI2:
                formulaTitleText.text = $"P = R × I² ({titleContext})";
                formulaValuesText.text = $"{powerP:F1} = {resistanceR:F1} × {currentI:F1}²";
                break;

            case FormulaType.Power_U2R:
                formulaTitleText.text = $"P = U² / R ({titleContext})";
                formulaValuesText.text = $"{powerP:F1} = {voltageU:F1}² / {resistanceR:F1}";
                break;
        }
    }
}
