using UnityEngine;

public class SkinManager : MonoBehaviour
{
    public static SkinManager Instance { get; private set; }

    public MascotSkin[] allSkins;

    private int equippedSkinID;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        LoadEquippedSkin();
    }

    public void LoadEquippedSkin()
    {
        equippedSkinID = PlayerPrefs.GetInt("CharacterEquipada", 0);
    }

    public Sprite GetCurrentSprite(MascotPose pose)
    {
        if(allSkins == null || allSkins.Length == 0) return null;

        int safeID = Mathf.Clamp(equippedSkinID, 0, allSkins.Length - 1);
        return allSkins[safeID].GetPoseSprite(pose);
    }
}
