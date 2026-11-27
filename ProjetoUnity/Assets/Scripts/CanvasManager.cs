using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    [SerializeField] private GameObject gameDesktop;
    [SerializeField] private GameObject gameMobile;

    private void Awake()
    {
        if(Application.isMobilePlatform)
        {
            if(IsTablet())
            {
                gameDesktop.SetActive(true);
                gameMobile.SetActive(false);
            }
            else
            {
                gameDesktop.SetActive(false);
                gameMobile.SetActive(true);
            }
        }
        else
        {
            gameDesktop.SetActive(true);
            gameMobile.SetActive(false);
        }
    }

    private bool IsTablet()
    {
        float dpi = Screen.dpi > 0 ? Screen.dpi : 160f;

        float widthInches = Screen.width / dpi;
        float heightInches = Screen.height / dpi;

        float diagonalInches = Mathf.Sqrt(Mathf.Pow(widthInches, 2) + Mathf.Pow(widthInches, 2));

        return diagonalInches >= 6.8f;
    }
}
