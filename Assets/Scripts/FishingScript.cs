using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishingScript : MonoBehaviour
{
    public float descendSpeed = 5f; // Velocidade de descida
    public float ascendSpeed = 3f; // Velocidade de subida
    public float maxDepth = -5f;   // Profundidade máxima que a linha pode alcançar
    public float topLimit = 2f;    // Limite superior da linha

    private bool isDescending = false; // Indica se a linha está descendo

    public int FishCollected;
    public int FishMax;
    public GameObject EndFishingScreen;

    public AnzolDetector anzol;

    void Update()
    {
        if (PlayerMovement.instance.isInteracting)
        {
            // Linha descendo enquanto o botão está pressionado
            isDescending = true;
        }
        else
        {
            // Linha sobe quando o botão é solto
            isDescending = false;
        }

        MoveLine();
    }

    void MoveLine()
    {
        if (isDescending)
        {
            // Desce até a profundidade máxima
            if (transform.position.y > maxDepth)
            {
                transform.position += Vector3.down * descendSpeed * Time.deltaTime;
            }
        }
        else
        {
            // Sobe até o limite superior
            if (transform.position.y < topLimit)
            {
                transform.position += Vector3.up * ascendSpeed * Time.deltaTime;
            }
            else
            {
                if(anzol.CurrentFish != null)
                {
                    Debug.Log("Pescou!");
                    Destroy(anzol.CurrentFish.gameObject);
                    if (anzol.CurrentFish.isTrash)
                    {
                        ScoreManager.instance.AddFishingScore(-10);
                    }
                    else
                    {
                        ScoreManager.instance.AddFishingScore(25);
                        FishCollected++;
                        if(FishCollected == FishMax)
                        {
                            EndFishingScreen.SetActive(true);
                        }
                    }
                }
            }
        }
    }

    
}
