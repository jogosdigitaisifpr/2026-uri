using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class MenuMainManager : MonoBehaviour
{
    [SerializeField] private string Menu;
    [SerializeField] private GameObject painelMenuMain;
    [SerializeField] private GameObject painelOpcoes;
    [SerializeField] private GameObject painelSair;
    //[SerializeField] private GameObject blockInteractions;

    public void MenuMain()
    {
        painelMenuMain.SetActive(true);
        painelOpcoes.SetActive(false);
        painelSair.SetActive(false);
        //if(blockInteractions != null) blockInteractions.SetActive(true);

        Time.timeScale = 0f;
    }

    public void MenuOpcoes()
    {
        painelMenuMain.SetActive(false);
        painelOpcoes.SetActive(true);
        painelSair.SetActive(false);
    }

    public void MenuSair()
    {
        painelMenuMain.SetActive(false);
        painelOpcoes.SetActive(false);
        painelSair.SetActive(true);
    }

    public void VoltarJogo()
    {
        painelMenuMain.SetActive(false);
        //if(blockInteractions != null) blockInteractions.SetActive(false);

        Time.timeScale = 1f;
    }

    public void SairJogo()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(Menu);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
