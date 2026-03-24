using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NPCController : InteractableObject
{
    [SerializeField]
    private bool m_hasDialogue;
    [SerializeField]
    private string m_itemRequired;
    [SerializeField]
    private DialogueHandler m_dialogueHandler;
    [SerializeField]
    private bool m_hasCondition = false;

    public UnityEvent m_onInteract;


    public override void Interact()
    {
        base.Interact();

        if (m_hasDialogue)
        {
            print("TemDialogo");
            if (m_hasCondition)
            {
                print("TemCondicao");
                if (CheckCondition())
                {
                    if(GetComponent<DialogueChoicesHandler>() != null)
                    {
                        print("PegouChoicesHandler1");
                        m_dialogueHandler.ShowDialogue(true, GetComponent<DialogueChoicesHandler>().Choices, GetComponent<DialogueChoicesHandler>().CorrectChoice);
                    }
                    else
                    {
                        print("NãoTemChoicesHandler1");
                        m_dialogueHandler.ShowDialogue();
                    }
                    m_onInteract.Invoke();
                }
                else
                {
                    if (GetComponent<DialogueChoicesHandler>() != null)
                    {
                        print("PegouChoicesHandler2");
                        m_dialogueHandler.ShowDialogueNoCondition(true, GetComponent<DialogueChoicesHandler>().Choices, GetComponent<DialogueChoicesHandler>().CorrectChoice);
                    }
                    else
                    {
                        print("NãoTemChoicesHandler2");
                        m_dialogueHandler.ShowDialogueNoCondition();
                    }
                }
            }
            else
            {
                print("NãoTemCondicao");
                if (GetComponent<DialogueChoicesHandler>() != null)
                {
                    print("PegouChoicesHandler3");
                    m_dialogueHandler.ShowDialogue(true, GetComponent<DialogueChoicesHandler>().Choices, GetComponent<DialogueChoicesHandler>().CorrectChoice);
                }
                else
                {
                    print("NãoTemChoicesHandler3");
                    m_dialogueHandler.ShowDialogue();
                }
                m_onInteract.Invoke();
            }
        }
    }

    private bool CheckCondition()
    {
        bool isConditionMet = PlayerPrefs.GetInt($"Has_{m_itemRequired}") == 1;

        return isConditionMet;
    }

    public override void OutOfRange()
    {
        base.OutOfRange();
        m_dialogueHandler.HideDialogue();
    }
}
