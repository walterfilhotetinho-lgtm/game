using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectibleFish : MonoBehaviour
{
    public float speed = 2f; // Velocidade do peixe
    public float movementRange = 5f; // Distância máxima de movimento
    public float distancia;
    public bool canMove = true;
    public bool isTrash = false;

    private Vector3 startPosition;
    public Vector3 lastPosition;

    void Start()
    {
        startPosition = transform.position; // Posição inicial do peixe
    }

    void Update()
    {
        if (canMove)
        {
            // Movimento oscilatório (esquerda e direita)
            float movement = Mathf.PingPong(Time.time * speed, movementRange) - (movementRange / 2);

            transform.position = startPosition + new Vector3(movement, 0, 0);
            GetComponent<SpriteRenderer>().flipX = transform.position.x > lastPosition.x;
            Debug.Log($"{transform.position.x}, {lastPosition.x}");
            lastPosition = transform.position;
        }
    }

    public void SetCanMove(bool flag)
    {
        canMove = flag;
    }
}
