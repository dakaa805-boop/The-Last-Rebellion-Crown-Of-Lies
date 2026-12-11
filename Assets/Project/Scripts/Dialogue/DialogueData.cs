
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewDialogue",
    menuName = "Crown of Ashes/Dialogue Data"
)]
public class DialogueData : ScriptableObject
{
    [Header("Dialogue Information")]
    public string dialogueID;
    public string dialogueTitle;

    [Header("Dialogue Content")]
    public List<DialogueLine> dialogueLines =
        new List<DialogueLine>();
}
