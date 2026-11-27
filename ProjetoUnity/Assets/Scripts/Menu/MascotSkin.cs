using UnityEngine;

public enum MascotPose
{
    Pose1,
    Pose2,
    Pose3
}

[CreateAssetMenu(fileName = "NovaSkinGatoWatt", menuName = "GatoWatt/Skin")]
public class MascotSkin : ScriptableObject
{
    [Header("Shop Infos")]
    public string SkinName;
    public int price;
    public Sprite shopSprite;

    [Header("Pose Variations")]
    public Sprite pose1;
    public Sprite pose2;
    public Sprite pose3;

    public Sprite GetPoseSprite(MascotPose pose)
    {
        switch(pose)
        {
            case MascotPose.Pose2: return pose2;
            case MascotPose.Pose3: return pose3;
            default: return pose1;
        }
    }
}
