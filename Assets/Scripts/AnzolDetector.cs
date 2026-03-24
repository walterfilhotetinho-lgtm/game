using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnzolDetector : MonoBehaviour
{
    public CollectibleFish CurrentFish;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Fish"))
        {
            if (CurrentFish == null)
            {
                AudioManager.instance.PlaySound(collision.gameObject.GetComponent<CollectibleItem>().SoundOnCollect);
                // Detecta contato com um peixe
                collision.gameObject.transform.SetParent(transform);
                CurrentFish = collision.gameObject.GetComponent<CollectibleFish>();
                CurrentFish.SetCanMove(false);
                Debug.Log("Peixe coletado!");
            }
        }
        if (collision.CompareTag("Shirt"))
        {
            AudioManager.instance.PlaySound(collision.gameObject.GetComponent<CollectibleItem>().SoundOnCollect);
            if (collision.gameObject.GetComponent<CollectibleFish>() != null && collision.gameObject.GetComponent<CollectibleFish>().isTrash)
            {
                ScoreManager.instance.AddFishingScore(-10);
                Destroy(collision.gameObject);
                return;
            }
            ScoreManager.instance.AddFishingScore(25);
            Destroy(collision.gameObject);
        }

    }
}
