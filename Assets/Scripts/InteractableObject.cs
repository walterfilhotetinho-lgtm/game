using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [SerializeField]
    protected bool isPlayerInRange; // Verifica se o jogador está no alcance
    [SerializeField]
    protected bool needInteraction = true;
    public string interactionMessage = "Pressione E para interagir"; // Mensagem de interação
    public AudioClip interactionClip;

    void Update()
    {
        // Verifica se o jogador está no alcance e a tecla E foi pressionada
        if (isPlayerInRange)
        {
            if (!needInteraction)
            {
                Interact();
                return;
            }

            if (PlayerMovement.instance.isInteracting)
            {
                Interact();
                PlayerMovement.instance.isInteracting = false;
                return;
            }
        }
    }

    public virtual void Interact()
    {
        if(AudioManager.instance != null)
        {
            AudioManager.instance.PlaySound(interactionClip);
        }
        // Código para a interação
        Debug.Log("Interagiu com o objeto!");
    }
    public virtual void OutOfRange()
    {
        Debug.Log("Saiu do alcance do objeto.");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log(interactionMessage); // Exibe a mensagem de interação
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            OutOfRange();
        }
    }
}
