using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [SerializeField]
    private int m_generalScore;
    [SerializeField]
    private int m_storeScore;
    [SerializeField]
    private int m_pitfallScore;
    [SerializeField]
    private int m_fishingScore;
    [SerializeField]
    private TMP_Text m_pitfallScoreLabel;
    [SerializeField]
    private TMP_Text m_storeScoreLabel;
    [SerializeField]
    private TMP_Text m_fishingScoreLabel;

    public int PitfallScore => m_pitfallScore;
    public int GeneralScore => m_generalScore;
    public int StoreScore => m_storeScore;
    public int FishingScore => m_fishingScore;
    private void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(m_pitfallScoreLabel != null)
        {
            m_pitfallScoreLabel.text = m_pitfallScore.ToString();
        }
        if(m_storeScoreLabel != null)
        {
            m_storeScoreLabel.text = $"{m_storeScore} Pontos";
        }
        if (m_fishingScoreLabel != null)
        {
            m_fishingScoreLabel.text = $"{m_fishingScore}";
        }
    }

    public void AddScore(int value)
    {
        m_generalScore += value;
    }
    public void AddPitfallScore(int value)
    {
        m_pitfallScore += value;
    }
    public void AddStoreScore(int value)
    {
        m_storeScore += value;
    }
    public void AddFishingScore(int value)
    {
        m_fishingScore += value;
    }
}
