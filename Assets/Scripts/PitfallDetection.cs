using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PitfallDetection : MonoBehaviour
{
    public GameObject Hook;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Hook"))
        {
            Hook = collision.gameObject;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if ( Hook == collision.gameObject && collision.gameObject.CompareTag("Hook"))
        {
            Hook = null;
        }
    }
}
