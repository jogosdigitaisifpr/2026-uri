using UnityEngine;

public class PhaseDialogues : MonoBehaviour
{
    [SerializeField] private DialogueSequence startSequence; // Reproduzido no início da fase
    [SerializeField] private DialogueSequence hintSequence; // Reproduzido ao pedir uma dica
    [SerializeField] private DialogueSequence endSequence; // Reproduzido ao final da fase

    private void Start()
    {
        if(GatoWattManager.Instance != null && hintSequence != null) GatoWattManager.Instance.SetActiveHint(hintSequence);
        if(startSequence != null && GatoWattManager.Instance != null) GatoWattManager.Instance.PlaySequence(startSequence);
    }

    private void OnEnable()
    {
        PhaseManager.OnPhaseCompleted += PlayEndSequence;
    }

    private void OnDisable()
    {
        PhaseManager.OnPhaseCompleted -= PlayEndSequence;
    }

    public void PlayEndSequence()
    {
        if(endSequence != null && GatoWattManager.Instance != null) GatoWattManager.Instance.PlaySequence(endSequence);
    }
}
