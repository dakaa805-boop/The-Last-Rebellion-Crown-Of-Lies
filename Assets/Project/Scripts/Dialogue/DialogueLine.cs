
using System;
using UnityEngine;

[Serializable]
public class DialogueLine
{
    [Header("Speaker")]
    public string speakerName;

    [TextArea(3, 6)]
    public string dialogueText;
}
