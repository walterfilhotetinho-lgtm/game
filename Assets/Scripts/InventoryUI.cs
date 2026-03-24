using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{

    [SerializeField]
    private List<GameObject> inventory = new List<GameObject>();
    [SerializeField]
    private GameObject EndGameScreen;

    // Update is called once per frame
    void Update()
    {
        if(PlayerPrefs.GetInt("Has_item_resumo") == 1)
        {
            inventory[0].GetComponent<Image>().color = Color.white;
        }
        if(PlayerPrefs.GetInt("Has_item_experiencia") == 1)
        {
            inventory[1].GetComponent<Image>().color = Color.white;
        }
        if(PlayerPrefs.GetInt("Has_item_habilidade") == 1)
        {
            inventory[2].GetComponent<Image>().color = Color.white;
            EndGameScreen.SetActive(true);
        }
    }
}
