using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PhaseManager : MonoBehaviour
{
    public static PhaseManager instance;

    [Header("Phase Objectives Settings")]
    private string phaseName;
    public List<PhaseObjective> objectives = new List<PhaseObjective>();
    [SerializeField] private GameObject phaseCompletePanel;
    [SerializeField] private Image[] stars;
    [SerializeField] private Sprite starFull;
    [SerializeField] private Sprite starEmpty;

    [Header("Phase State")]
    [SerializeField] private int currentStars = 0;
    [SerializeField] private bool phaseFinised = false;

    public bool CanCompletePhase { get; private set; } = false;
    
    public static Action<bool> OnCanCompletePhaseChanged;
    public static Action<int> OnStarsUpdated;
    public static Action OnPhaseCompleted;
    public static Action OnPhaseStarted;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        phaseName = SceneManager.GetActiveScene().name;

        OnPhaseStarted?.Invoke();
    }

    void OnEnable()
    {
        CircuitSolver.OnSimulationUpdated += CheckObjectives;
    }

    void OnDisable()
    {
        CircuitSolver.OnSimulationUpdated -= CheckObjectives;
    }

    private void CheckObjectives()
    {
        if(phaseFinised) return;

        int completedRequiredCount = 0;
        int totalRequiredCount = 0;
        int totalCompletedCount = 0;

        foreach(var objective in objectives)
        {
            if(objective == null) continue;

            objective.Evaluate();

            if(objective.isCompleted) totalCompletedCount++;

            if(objective.isRequiredForCompletion)
            {
                totalRequiredCount++;
                if(objective.isCompleted) completedRequiredCount++;
            }
        }

        CalculateStars(totalCompletedCount, objectives.Count);

        bool readyToFinish = (totalRequiredCount > 0 && completedRequiredCount == totalRequiredCount);

        if(readyToFinish != CanCompletePhase)
        {
            CanCompletePhase = readyToFinish;
            OnCanCompletePhaseChanged?.Invoke(CanCompletePhase);
        }
    }

    private void CalculateStars(int completed, int total)
    {
        int newStars = 0;

        if(completed == total) 
        {
            newStars = 3;

            stars[0].sprite = starFull;
            stars[1].sprite = starFull;
            stars[2].sprite = starFull;
        }
        else if(completed >= Mathf.CeilToInt(total * 0.5f))
        {
            newStars = 2;

            stars[0].sprite = starFull;
            stars[1].sprite = starFull;
            stars[2].sprite = starEmpty;
        } 
        else if(completed >= 0)
        {
            newStars = 1;

            stars[0].sprite = starFull;
            stars[1].sprite = starEmpty;
            stars[2].sprite = starEmpty;
        } 

        if(newStars != currentStars)
        {
            currentStars = newStars;
            OnStarsUpdated?.Invoke(currentStars);
            // Debug.Log($"Estrelas atualizadas: {currentStars}");
        }
    }

    public void ConfirmCompletePhase()
    {
        if(!CanCompletePhase || phaseFinised) return;

        phaseFinised = true;

        int estrelasAnteriores = PlayerPrefs.GetInt("Stars_" + phaseName, 0);
        int novasEstrelas = currentStars - estrelasAnteriores; // Só adiciona à carteira a diferença de estrelas conquistadas

        if (novasEstrelas > 0)
        {
            int saldoAtual = PlayerPrefs.GetInt("EstrelasDisponiveis", 0);
            saldoAtual += novasEstrelas;
            
            PlayerPrefs.SetInt("EstrelasDisponiveis", saldoAtual);
            // Debug.Log("Saldo de Estrelas: " + saldoAtual);
        }
        if (currentStars > estrelasAnteriores) // Salva a melhor pontuação da fase
        {
            PlayerPrefs.SetInt("Stars_" + phaseName, currentStars); 
        }

        PlayerPrefs.Save();

        UnlockNewLevel();
        OnPhaseCompleted?.Invoke();
        // Debug.Log($"{phaseName} concluida com {currentStars} estrelas");

        phaseCompletePanel.SetActive(true);
    }

    public void NextLevel(string phaseName)
    {
        SceneManager.LoadScene(phaseName);
    }

    private void UnlockNewLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;

        if (currentIndex >= PlayerPrefs.GetInt("ReachedIndex", 1))
        {
            PlayerPrefs.SetInt("ReachedIndex", currentIndex + 1);

            PlayerPrefs.SetInt(
                "UnlockedLevel",
                PlayerPrefs.GetInt("UnlockedLevel", 1) + 1
            );

            PlayerPrefs.Save();

            // Debug.Log("Próxima fase desbloqueada!");
        }
    }
}
