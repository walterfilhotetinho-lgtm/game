using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InteractionBtn : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    public PlayerMovement m_player;
    private void OnEnable()
    {
        
    }
    private void OnDisable()
    {
        
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        m_player.isInteracting = false;
            }

    public void OnPointerDown(PointerEventData eventData)
    {
        m_player.isInteracting = true;
    }
}
