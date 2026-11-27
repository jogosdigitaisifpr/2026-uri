using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectLevels : MonoBehaviour
{
    public Button[] buttons;

    [Header("Cores dos niveis")]
    public Color unlockedColor = Color.white;
    public Color lockedColor = Color.gray;

    private void Awake()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        for (int i = 0; i < buttons.Length; i++)
        {
            bool isUnlocked = i < unlockedLevel;

            buttons[i].interactable = isUnlocked;

            Image buttonImage = buttons[i].GetComponent<Image>();

            if (buttonImage != null)
            {
                buttonImage.color = isUnlocked ? unlockedColor : lockedColor;
            }
        }
    }

    public void OpenFases1(int levelId1)
    {
        string levelName = "N1_F" + levelId1;
        SceneManager.LoadScene(levelName);
    }

    public void OpenFases2(int levelId2)
    {
        string levelName = "N2_F" + levelId2;
        SceneManager.LoadScene(levelName);
    }

    public void OpenFases3(int levelId3)
    {
        string levelName = "N3_F" + levelId3;
        SceneManager.LoadScene(levelName);
    }

    public void OpenFreeDraw()
    {
        string levelName = "FreeDraw";
        SceneManager.LoadScene(levelName);
    }
}