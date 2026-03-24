using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarScript : MonoBehaviour
{
    public List<Transform> pathPoints; // Lista de pontos que o objeto deve seguir
    public float speed = 2f; // Velocidade de movimento do objeto

    public Sprite Up;
    public Sprite Down;
    public Sprite Left;
    public Sprite Right;
    private int currentPointIndex = 0;
    public Vector2 Direction;

    void Update()
    {
        if (pathPoints.Count == 0) return; // Certifique-se de que há pontos no caminho

        // Obtenha a posição do ponto atual
        Transform targetPoint = pathPoints[currentPointIndex];

        // Movimenta o objeto na direção do ponto atual
        transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, speed * Time.deltaTime);
        
        Vector3 direction = targetPoint.position - transform.position;
        Direction = direction;
        if (direction.y > 0.2f && direction.y > direction.x)
        {
            GetComponent<SpriteRenderer>().sprite = Up;
        }
        else if (direction.y < -0.2f && direction.y < direction.x)
        {
            GetComponent<SpriteRenderer>().sprite = Down;
        }
        else if (direction.x > 0.2f && direction.x > direction.y)
        {
            GetComponent<SpriteRenderer>().sprite = Right;
        }
        else if (direction.x < -0.2f && direction.x < direction.y)
        {
            GetComponent<SpriteRenderer>().sprite = Left;
        }

        // Verifica se o objeto chegou ao ponto atual
        if (Vector3.Distance(transform.position, targetPoint.position) < 0.1f)
        {
            currentPointIndex++; // Passa para o próximo ponto

            // Se chegou ao final da lista, reinicie ou pare
            if (currentPointIndex >= pathPoints.Count)
            {
                currentPointIndex = 0; // Reinicia o caminho (ou remova esta linha para parar no final)
            }
        }
    }
}
