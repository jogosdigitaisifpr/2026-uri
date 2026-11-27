using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using FMOD.Studio;

public class AudioManager : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider effectsSlider;

    [Header("FMOD Buses")]
    [SerializeField] private string musicBusPath = "bus:/Music";
    [SerializeField] private string effectsBusPath = "bus:/SFX";

    private Bus musicBus;
    private Bus effectsBus;

    private const string MusicVolumeKey = "MusicVolume";
    private const string EffectsVolumeKey = "EffectsVolume";

    private void Awake()
    {
        // Pega os Buses do FMOD
        musicBus = RuntimeManager.GetBus(musicBusPath);
        effectsBus = RuntimeManager.GetBus(effectsBusPath);

        // Carrega os volumes salvos
        float musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        float effectsVolume = PlayerPrefs.GetFloat(EffectsVolumeKey, 1f);

        // Coloca os Sliders nos valores salvos
        musicSlider.value = musicVolume;
        effectsSlider.value = effectsVolume;

        // Aplica os volumes
        musicBus.setVolume(musicVolume);
        effectsBus.setVolume(effectsVolume);
    }

    private void Start()
    {
        // Quando o Slider mudar, chama as fun��es
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        effectsSlider.onValueChanged.AddListener(SetEffectsVolume);
    }

    public void SetMusicVolume(float value)
    {
        musicBus.setVolume(value);

        PlayerPrefs.SetFloat(MusicVolumeKey, value);
        PlayerPrefs.Save();
    }

    public void SetEffectsVolume(float value)
    {
        effectsBus.setVolume(value);

        PlayerPrefs.SetFloat(EffectsVolumeKey, value);
        PlayerPrefs.Save();
    }
}