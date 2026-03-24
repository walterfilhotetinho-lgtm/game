using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenericButton : MonoBehaviour
{
    [SerializeField]
    private AudioClip m_onClickSound;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayClickSound()
    {
        if(AudioManager.instance != null)
        {
            AudioManager.instance.PlaySound(m_onClickSound);
        }
    }
}
