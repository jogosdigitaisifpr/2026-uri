using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance {get; private set; }

    [Serializable]
    public struct ComponentAmount
    {
        public ComponentDefinition component;
        public int initialAmount;
    }

    [SerializeField] private List<ComponentAmount> phaseInventory = new List<ComponentAmount>();

    private Dictionary<ComponentDefinition, int> currentCounts = new Dictionary<ComponentDefinition, int>();

    public event Action<ComponentDefinition, int> OnItemCountChanged;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        InitializeInventory();
    }

    private void InitializeInventory()
    {
        currentCounts.Clear();
        foreach(var item in phaseInventory)
        {
            if(item.component != null && !currentCounts.ContainsKey(item.component))
            {
                currentCounts.Add(item.component, item.initialAmount);
            }
        }
    }

    public bool CanSpawn(ComponentDefinition component) // Verifica se há unidades disponíveis para o item solicitado
    {
        if(component == null) return false;

        if(currentCounts.TryGetValue(component, out int count)) return count > 0;

        return true;
    }

    public int GetCurrentCount(ComponentDefinition component) // Retorna a quantidade atual de um determinado item
    {
        if(currentCounts.TryGetValue(component, out int count)) return count;

        return 0;
    }

    public void ConsumeItem(ComponentDefinition component) // Consome 1 unidade do inventário ao posicionar na grid
    {
        if(component == null) return;

        if(currentCounts.ContainsKey(component) && currentCounts[component] > 0)
        {
            currentCounts[component]--;
            OnItemCountChanged?.Invoke(component, currentCounts[component]);
        }
    }

    public void ReturnItem(ComponentDefinition component) // Retorna 1 unidade ao inventário ao retirar da grid
    {
        if(component == null) return;

        if(currentCounts.ContainsKey(component))
        {
            currentCounts[component]++;
            OnItemCountChanged?.Invoke(component, currentCounts[component]);
        }
    }
}
