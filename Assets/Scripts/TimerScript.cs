using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class TimerScript : MonoBehaviour
{
    public float timeRemaining = 30f; // Tempo inicial do timer (em segundos)
    public TMP_Text timerText; // Referência ao elemento de UI Text na cena

    public UnityEvent OnTimerFinish;
    private bool timerRunning = false; // Verifica se o timer está rodando

    void Start()
    {
        timerRunning = true; // Iniciar automaticamente
    }

    void Update()
    {
        if (timerRunning)
        {
            if (timeRemaining > 0)
            {
                // Decrementa o tempo restante
                timeRemaining -= Time.deltaTime;

                // Atualiza o texto na tela
                UpdateTimerDisplay(timeRemaining);
            }
            else
            {
                // Quando o tempo chegar a zero, pare o timer
                timeRemaining = 0;
                timerRunning = false;
                UpdateTimerDisplay(timeRemaining);
                Debug.Log("Tempo acabou!");
                OnTimerFinish?.Invoke();
            }
        }
    }

    void UpdateTimerDisplay(float timeToDisplay)
    {
        // Formata o tempo em minutos e segundos e mostra no UI Text
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
