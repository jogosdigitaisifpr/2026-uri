using UnityEngine;
using FMODUnity;

public class BotaoSom : MonoBehaviour
{
    [SerializeField] private StudioEventEmitter emitter;

    public void TocarSom()
    {
        emitter.Play();
    }
}
