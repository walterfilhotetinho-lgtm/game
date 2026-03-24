using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueChoicesHandler : MonoBehaviour
{
    [SerializeField]
    private List<string> m_choices;
    [SerializeField]
    private int m_correctChoice;

    public int CorrectChoice => m_correctChoice;
    public List<string> Choices => m_choices;

}
