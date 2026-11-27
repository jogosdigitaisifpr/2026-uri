using UnityEngine;
using UnityEngine.UI;

public class PersonagemSprite : MonoBehaviour
{
    [SerializeField] private Image characterImage;

    private void Start()
    {
        UpdateImage();
    }

    public void UpdateImage()
    {
        if(SkinManager.Instance != null && characterImage != null)
        {
            characterImage.sprite = SkinManager.Instance.GetCurrentSprite(MascotPose.Pose1);
        }
    }
}