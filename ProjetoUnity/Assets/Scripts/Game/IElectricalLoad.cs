using UnityEngine;

public interface IElectricalLoad
{
    float GetResistance();
    void SetPowerState(bool state);
    void UpdatePowerValue(float calculatedPower);
    GameObject GetNodeA();
    GameObject GetNodeB();
}
