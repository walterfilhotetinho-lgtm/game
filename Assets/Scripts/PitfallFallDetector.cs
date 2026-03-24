using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PitfallFallDetector : MonoBehaviour
{
    [SerializeField]
    private Pitfall m_pitfall;
    [SerializeField]
    private GameObject m_endPitfallScreen;
    [SerializeField]
    private GameObject m_player;
    [SerializeField]
    private Transform m_playerSpawn;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (SceneManager.GetActiveScene().name.Equals("Pitfall"))
        {
            if (collision.collider.CompareTag("Player") && !gameObject.CompareTag("EndPitfall"))
            {
                m_pitfall.ResetPlayer();
            }
            if (collision.collider.CompareTag("Player") && gameObject.CompareTag("EndPitfall"))
            {
                m_endPitfallScreen.SetActive(true);
            }
        }
        if (SceneManager.GetActiveScene().name.Equals("Raid"))
        {
            if (collision.collider.CompareTag("Player") && !gameObject.CompareTag("EndPitfall"))
            {
                m_player.transform.position = m_playerSpawn.position;
            }
            if (collision.collider.CompareTag("Player") && gameObject.CompareTag("EndPitfall"))
            {
                m_endPitfallScreen.SetActive(true);
            }
        }
    }
}
