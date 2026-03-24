using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CurriculoUI : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> sections = new List<GameObject>();
    [SerializeField]
    private Button m_sendButton;
    void Update()
    {
        if (PlayerPrefs.GetInt("Has_item_resumo") == 1)
        {
            sections[0].gameObject.SetActive(true);
        }
        if (PlayerPrefs.GetInt("Has_item_experiencia") == 1)
        {
            sections[1].gameObject.SetActive(true);
        }
        if (PlayerPrefs.GetInt("Has_item_habilidade") == 1)
        {
            sections[2].gameObject.SetActive(true);
        }

        if(sections.All(x => x.activeSelf))
        {
            m_sendButton.interactable = true;
        }
    }
}
