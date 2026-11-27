using UnityEngine;

[CreateAssetMenu(fileName = "NewComponent", menuName = "Circuit/Component Definition")]
public class ComponentDefinition : ScriptableObject
{
    public string itemID;

    public GameObject prefab;
}
