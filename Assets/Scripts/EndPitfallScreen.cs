using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EndPitfallScreen : MonoBehaviour
{
    [SerializeField]
    private TMP_Text m_scoreLabel;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        m_scoreLabel.text = ScoreManager.instance.PitfallScore.ToString();  
    }
}
