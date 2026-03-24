using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text m_text;
    [SerializeField]
    private GameObject m_choices;
    [SerializeField]
    private List<Button> m_choicesBtns;
    [SerializeField]
    private AudioClip m_successSFX;
    [SerializeField]
    private AudioClip m_failSFX;

    public void ShowDialogue(string text, bool showChoices = false, List<string> choices = null, int correctChoice = 0, Action onCorrectChoicePicked = null)
    {
        m_text.text = text;
        if (gameObject.activeSelf)
        {
            return;
        }
        gameObject.SetActive(true);
        m_choices.SetActive(showChoices);
        if (showChoices)
        {
            for (int i = 0; i < m_choicesBtns.Count; i++)
            {
                m_choicesBtns[i].onClick.RemoveAllListeners();
                m_choicesBtns[i].onClick.AddListener(() => HideDialogue());
                m_choicesBtns[i].GetComponentInChildren<TMP_Text>().text = choices[i];
                AudioClip clip = m_failSFX;
                if (i == correctChoice)
                {
                    m_choicesBtns[i].onClick.AddListener(() => onCorrectChoicePicked?.Invoke());
                    m_choicesBtns[i].onClick.AddListener(() => HideDialogue());
                    clip = m_successSFX;
                    
                }
                m_choicesBtns[i].onClick.AddListener(() => AudioManager.instance.PlaySound(clip));
            }
        }

    }

    public void HideDialogue()
    {
        gameObject.SetActive(false);
        m_choices.SetActive(false);

        for (int i = 0; i < m_choicesBtns.Count; i++)
        {
            m_choicesBtns[i].onClick.RemoveAllListeners();
        }
    }
}
