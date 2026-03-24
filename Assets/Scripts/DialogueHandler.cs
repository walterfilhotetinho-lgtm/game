using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueHandler : MonoBehaviour
{
    [SerializeField]
    private string m_dialogueText;
    [SerializeField]
    private string m_dialogueTextNoCondition;
    [SerializeField]
    private DialogueUI m_dialogueUI;


    public void ShowDialogue(bool showChoices = false, List<string> choices = null, int correctChoice = 0)
    {
        m_dialogueUI.ShowDialogue(m_dialogueText, showChoices, choices, correctChoice, () => Callback());
    }
    public void ShowDialogueNoCondition(bool showChoices = false, List<string> choices = null, int correctChoice = 0)
    {
        m_dialogueUI.ShowDialogue(m_dialogueTextNoCondition, showChoices, choices, correctChoice, () => Callback());
    }
    public void HideDialogue()
    {
        m_dialogueUI.HideDialogue();
    }

    private void Callback()
    {
        ScoreManager.instance.AddStoreScore(50);
        HideDialogue();
    }
}
