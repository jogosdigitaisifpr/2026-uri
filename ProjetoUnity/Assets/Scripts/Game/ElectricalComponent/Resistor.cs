using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class Resistor : ElectricalComponent, IElectricalLoad
{
    [SerializeField] private TMP_Text resistanceText;
    [NonSerialized] public float resistance = 10f;

    public float power {get; private set;}
    [NonSerialized] public float nominalPower = 15f;

    [SerializeField] private Image[] bands;

    private readonly Color[] colorCode = new Color[]
    {
        new Color(0f, 0f, 0f),          // 0 - Preto
        new Color(0.55f, 0.27f, 0.07f), // 1 - Marrom
        new Color(1f, 0f, 0f),          // 2 - Vermelho
        new Color(1f, 0.5f, 0f),        // 3 - Laranja
        new Color(1f, 1f, 0f),          // 4 - Amarelo
        new Color(0.13f, 0.55f, 0.13f), // 5 - Verde
        new Color(0f, 0f, 1f),          // 6 - Azul
        new Color(0.58f, 0f, 0.83f),    // 7 - Violeta
        new Color(0.5f, 0.5f, 0.5f),    // 8 - Cinza
        new Color(1f, 1f, 1f)           // 9 - Branco
    };

    private readonly Color goldColor = new Color(0.83f, 0.68f, 0.21f);
    private readonly Color silverColor = new Color(0.75f, 0.75f, 0.75f);

    private void Start()
    {
        resistanceText.text = $"{resistance}Ω";
        UpdateColorBands();

        CircuitSolver.RegisterLoad(this);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if(CircuitSolver.instance != null) CircuitSolver.RegisterLoad(this); // Registro dinâmico
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        CircuitSolver.UnregisterLoad(this); // Saída dinâmica
    }

    public void ChangeResistaince(float amount)
    {
        resistance += amount;

        if(resistance < 2f) resistance = 2f;

        resistanceText.text = $"{resistance}Ω";

        UpdateColorBands();

        CircuitSolver.OnCircuitChanged?.Invoke();
    }

    public float GetResistance() => resistance;
    public GameObject GetNodeA() => nodeA;
    public GameObject GetNodeB() => nodeB;

    public void SetPowerState(bool state)
    {
        if(!state) power = 0;
    }

    public void UpdatePowerValue(float calculatedPower)
    {
        power = calculatedPower;
    }

    private void UpdateColorBands()
    {
        if(bands == null || bands.Length < 3) return;

        float res = Mathf.Max(resistance, 0.001f);

        int digits = Mathf.FloorToInt(Mathf.Log10(res));
        int powerOf10 = digits - 1;

        float sigFloat = res / Mathf.Pow(10f, powerOf10);
        int sig = Mathf.RoundToInt(sigFloat);

        if(sig >= 100)
        {
            sig /= 10;
            powerOf10++;
        }

        int digit1 = Mathf.Clamp(sig / 10, 0, 9);
        int digit2 = Mathf.Clamp(sig % 10, 0, 9);
        int multiplier = powerOf10;

        bands[0].color = colorCode[digit1];
        bands[1].color = colorCode[digit2];

        if(multiplier >= 0 && multiplier <= 9) bands[2].color = colorCode[multiplier];
        else if(multiplier == -1) bands[2].color = goldColor;
        else if(multiplier == -2) bands[2].color = silverColor;

        if(bands.Length >= 4) bands[3].color = goldColor;
    }
}
