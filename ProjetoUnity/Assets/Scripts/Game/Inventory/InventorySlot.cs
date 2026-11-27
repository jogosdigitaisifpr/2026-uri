using TMPro;
using UnityEngine;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] private ComponentDefinition componentDef;
    [SerializeField] private Transform circuitLayer;

    [SerializeField] private TMP_Text countText;

    private ElectricalComponent currentReadyComponent;
    private GameObject currentPrefabClone;

    private float confiureNomianlPower = -1f;

    private void Start()
    {
        if(InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnItemCountChanged += UpdateSlot;

            int currentCount = InventoryManager.Instance.GetCurrentCount(componentDef);
            UpdateSlot(componentDef, currentCount);
        }
    }

    private void OnDestroy()
    {
        if(InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnItemCountChanged -= UpdateSlot;
        }
    }

    private void UpdateSlot(ComponentDefinition def, int count)
    {
        if(def != componentDef) return;

        if(countText != null)
        {
            countText.text = count.ToString();
            countText.color = (count == 0) ? Color.red : Color.white;
        }

        if(currentReadyComponent == null)
        {
            SpawnReadyComponent();
        }
        
        if(currentReadyComponent != null)
        {
            currentReadyComponent.SetDraggable(count > 0);
        }
    }

    private void SpawnReadyComponent()
    {
        if(componentDef == null || componentDef.prefab == null) return;

        GameObject clone = Instantiate(componentDef.prefab, transform);
        currentPrefabClone = clone;

        clone.transform.SetAsFirstSibling();

        RectTransform rect = clone.GetComponent<RectTransform>();
        rect.anchoredPosition = Vector2.zero;
        rect.localScale = Vector3.one;

        Lamp lamp = clone.GetComponentInChildren<Lamp>();
        if(lamp != null)
        {
            lamp.ResetLamp();

            if(confiureNomianlPower > 0f) lamp.SetNominalPower(confiureNomianlPower);
        }

        currentReadyComponent = clone.GetComponentInChildren<ElectricalComponent>();
        if(currentReadyComponent != null)
        {
            currentReadyComponent.SetupAsInventoryItem(this, circuitLayer, clone);
        }
    }

    public void OnComponentGrabbed()
    {
        if(currentReadyComponent != null)
        {
            Lamp grabbedLamp = currentReadyComponent.GetComponent<Lamp>();
            if(grabbedLamp != null) confiureNomianlPower = grabbedLamp.nominalPower;
        }

        currentReadyComponent = null;
        currentPrefabClone = null;

        InventoryManager.Instance.ConsumeItem(componentDef);
    }
}
