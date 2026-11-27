using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private string CenadoJogo;
    [SerializeField] private string Shop;
    [SerializeField] private GameObject Nivel1;
    [SerializeField] private GameObject Nivel2;
    [SerializeField] private GameObject Nivel3;
    [SerializeField] private GameObject painelMenuPrincipal;
    [SerializeField] private GameObject painelSair;

    /*void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            AbrirSair();
        }
    }*/
    public void Play()
    {
        SceneManager.LoadScene(CenadoJogo);
    }
    public void Store()
    {
        SceneManager.LoadScene(Shop);
    }
    public void AbrirSair()
    {
        painelMenuPrincipal.SetActive(false);
        painelSair.SetActive(true);
    }
    public void SairJogo()
    {
        //android
        Application.Quit();
        //fecha o editor da unity
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
    public void AbrirMenu()
    {
        painelSair.SetActive(false);
        painelMenuPrincipal.SetActive(true);
    }

    public void OpenFases1(int levelId1)
    {
        string levelName = "Level1" + levelId1;
        SceneManager.LoadScene(levelName);
    }
}
