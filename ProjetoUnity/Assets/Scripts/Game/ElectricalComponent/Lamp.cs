using System;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using TMPro;

public class Lamp : ElectricalComponent, IElectricalLoad
{
    [SerializeField] private TMP_Text resistanceText;
    private const float PowerTolerancee = 0.05f;

    [NonSerialized]
    public float resistance = 10f;

    public float Power { get; private set; }

    public float nominalPower = 24f;
    public bool IsBurned { get; private set; } = false;
    public float Intensity => (!IsBurned && nominalPower > 0f) ? Mathf.Clamp01(Power / nominalPower) : 0f;
    public bool IsLit => !IsBurned && Intensity >= 0.05f;

    public float Voltage => Mathf.Sqrt(Mathf.Max(0f, Power * resistance));

    public float Current => resistance > 0f ? Mathf.Sqrt( Mathf.Max(0f, Power / resistance)) : 0f;

    [SerializeField] private Image lampImage;
    [SerializeField] private Sprite lampOn_1;
    [SerializeField] private Sprite lampOn_2;
    [SerializeField] private Sprite lampOn_3;
    [SerializeField] private Sprite lampOff;

    [SerializeField] private EventReference lampSound;
    [SerializeField] private EventReference lampBurnSound;

    private bool currentState = false;

    void Start()
    {
        resistanceText.text = $"{resistance}Ω";

        CircuitSolver.RegisterLoad(this);
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        if (CircuitSolver.instance != null) CircuitSolver.RegisterLoad(this);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        CircuitSolver.UnregisterLoad(this);
    }

    public void SetNominalPower(float newNominalPower)
    {
        nominalPower = Mathf.Max(0.1f, newNominalPower);
        
        if(!IsBurned) UpdatePowerValue(Power);
    }

    public void ChangeResistaince(float amount)
    {
        if(IsBurned) return;

        resistance += amount;

        if (resistance < 2f) resistance = 2f;

        resistanceText.text = $"{resistance}Ω";

        CircuitSolver.OnCircuitChanged?.Invoke();
    }

    public float GetResistance() => IsBurned ? -1f : resistance;
    public GameObject GetNodeA() => nodeA;
    public GameObject GetNodeB() => nodeB;

    public void SetPowerState(bool state)
    {
        if(IsBurned)
        {
            currentState = false;
            Power = 0f;

            if(lampImage != null) lampImage.sprite = lampOff;

            return;
        }
        
        if (state == currentState) return;

        currentState = state;

        if (!state)
        {
            Power = 0;
            if (lampImage != null) lampImage.sprite = lampOff;

            return;
        }

        RuntimeManager.PlayOneShot(lampSound);
    }

    public void UpdatePowerValue(float calculatedPower)
    {
        if(IsBurned)
        {
            Power = 0f;

            if(lampImage != null) lampImage.sprite = lampOff;

            return;
        }

        if(calculatedPower > nominalPower + PowerTolerancee)
        {
            BurnOut(calculatedPower);
            return;
        }

        Power = calculatedPower;

        if (lampImage != null)
        {
            float intensity = Mathf.Clamp01(Power / nominalPower);

            if (intensity < 0.05f) lampImage.sprite = lampOff;
            else if (intensity <= 0.3f) lampImage.sprite = lampOn_1;
            else if (intensity <= 0.6f) lampImage.sprite = lampOn_2;
            else lampImage.sprite = lampOn_3;
        }
    }

    private void BurnOut(float excessPower)
    {
        if(IsBurned) return;

        IsBurned = true;
        currentState = false;
        Power = 0f;

        if(lampImage != null) lampImage.sprite = lampOff;

        if(!lampBurnSound.IsNull) RuntimeManager.PlayOneShot(lampBurnSound, transform.position);

        Debug.LogWarning($"Sobrecarga! {gameObject.name} queimou ({excessPower}W > {nominalPower}W).");

        CircuitSolver.OnCircuitChanged?.Invoke();
    }

    public void ResetLamp()
    {
        IsBurned = false;
        currentState = false;
        Power = 0f;

        lampImage.sprite = lampOff;
    }
}