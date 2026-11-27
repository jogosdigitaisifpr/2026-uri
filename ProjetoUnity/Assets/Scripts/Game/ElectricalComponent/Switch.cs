using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;

public class Switch : ElectricalComponent, ISwitchControl
{
    [Header("Switch Settings")]
    [SerializeField] private Image switchImage;
    [SerializeField] private Sprite switchOn;
    [SerializeField] private Sprite switchOff;
    [SerializeField] private bool _isClosed = true;
    public bool IsClosed => _isClosed;
    private void Start()
    {
        UpdateVisual();
    }

    protected override void OnClick()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/interruptor_liga_desliga", transform.position);
        ToggleState();
    }

    public void ToggleState()
    {
        _isClosed = !_isClosed;
        UpdateVisual();

        CircuitSolver.OnCircuitChanged?.Invoke();
    }

    public void SetState(bool state) // Configuração manual
    {
        _isClosed = state;
        UpdateVisual();
        CircuitSolver.OnCircuitChanged?.Invoke();
    }

    private void UpdateVisual()
    {
        if(switchImage != null)
        {
            switchImage.sprite = _isClosed ? switchOn : switchOff;
        }
    }
}
