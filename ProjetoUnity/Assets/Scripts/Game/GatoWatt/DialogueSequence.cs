using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogueSequence", menuName = "GatoWatt/DialogueSequence")]
public class DialogueSequence : ScriptableObject
{
    [Tooltip("Nome interno para organização.")]
    public string sequenceName;

    [Tooltip("Lista de falas desta sequência.")]
    public List<DialogueLine> lines = new List<DialogueLine>();
}

[Serializable]
public struct DialogueLine
{
    [Tooltip("Nome do personagem.")]
    public string speakerName;

    [TextArea(3, 5)]
    [Tooltip("O texto que será exibido.")]
    public string text;

    [Tooltip("Expressão facial/pose para esta linha.")]
    public MascotPose mascotPose;

    public string highlightTargetID;
}
