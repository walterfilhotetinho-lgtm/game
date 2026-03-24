using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NewItemUI : MonoBehaviour
{
    [SerializeField]
    private GameObject m_resumoBG;
    [SerializeField]
    private GameObject m_expBG;
    [SerializeField]
    private GameObject m_habilidadesBG;

    [SerializeField]
    private TMP_Text m_titleText;
    [SerializeField]
    private TMP_Text m_descriptionText;

    public void Init(ItemSO item)
    {
        gameObject.SetActive(true);
        m_titleText.text = item.Name;
        m_descriptionText.text = item.Description;

        switch (item.Id)
        {
            case "item_resumo":
                m_resumoBG.SetActive(true);
                m_expBG.SetActive(false);
                m_habilidadesBG.SetActive(false);
                break;
            case "item_experiencia":
                m_expBG.SetActive(true);
                m_resumoBG.SetActive(false);
                m_habilidadesBG.SetActive(false);
                break;
            case "item_habilidade":
                m_habilidadesBG.SetActive(true);
                m_expBG.SetActive(false);
                m_resumoBG.SetActive(false);
                break;
            default:
                break;
        }
    }
}
