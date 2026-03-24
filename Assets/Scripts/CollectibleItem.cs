using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectibleItem : InteractableObject
{
    [SerializeField]
    private ItemSO m_item;
    [SerializeField]
    private AudioSource m_audioSource;
    [SerializeField]
    private AudioClip m_soundOnCollect;
    [SerializeField]
    private bool m_saveOnInventory = true;
    [SerializeField]
    private bool m_getPoints;

    public AudioClip SoundOnCollect => m_soundOnCollect;
    public override void Interact()
    {
        base.Interact();

        if (m_saveOnInventory)
        {
            PlayerPrefs.SetInt($"Has_{m_item.Id}", 1);
            Destroy(gameObject);
        }

        if (m_getPoints)
        {
            ScoreManager.instance.AddPitfallScore(50);
            Destroy(gameObject);
            return;
        }


        NewItemUI newItemUI = FindObjectOfType<NewItemUI>(includeInactive: true);
        if (newItemUI != null)
        {
            newItemUI.Init(m_item);
            Destroy(gameObject);
        }
    }
}
