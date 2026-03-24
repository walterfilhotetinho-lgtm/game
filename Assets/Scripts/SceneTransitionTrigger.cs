using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionTrigger : InteractableObject
{
    [SerializeField]
    private string m_sceneName;

    void Update()
    {
        // Verifica se o jogador está no alcance e a tecla E foi pressionada
        if (isPlayerInRange)
        {
            Interact();
        }
    }

    public override void Interact()
    {
        base.Interact();

        SceneManager.LoadScene(m_sceneName);
    }
}
