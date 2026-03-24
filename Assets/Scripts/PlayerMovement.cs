using System.Collections;
using System.Collections.Generic;
using Terresquall;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Velocidade de movimento do personagem
    public Rigidbody2D rb; // Referência ao Rigidbody2D do personagem
    private Vector2 movement; // Armazena a direção do movimento
    public bool isInteracting;

    public static PlayerMovement instance;

    [SerializeField]
    private Animator m_anim;
    [SerializeField]
    private RuntimeAnimatorController m_anim1;
    [SerializeField]
    private RuntimeAnimatorController m_anim2;
    [SerializeField]
    private RuntimeAnimatorController m_anim3;
    [SerializeField]
    private VirtualJoystick m_joystick;
    [SerializeField]
    private Button m_interactBtn;

    [Space(10)]
    [SerializeField]
    private Transform m_parqueMinduSpawn;
    [SerializeField]
    private Transform m_mercadoSpawn;
    [SerializeField]
    private GameObject m_balaoCuidado;
    [SerializeField]
    private AudioClip m_buzinaSFX;
    [SerializeField]
    private GameObject m_pauseMenu;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {

        switch (PlayerPrefs.GetInt("Anim"))
        {
            case 1:
                m_anim.runtimeAnimatorController = m_anim1;
                break;
            case 2:
                m_anim.runtimeAnimatorController = m_anim2;
                break;
            case 3:
                m_anim.runtimeAnimatorController = m_anim3;
                break;

        }
        if (SceneManager.GetActiveScene().name.Equals("ManazonDia2"))
        {
            switch (PlayerPrefs.GetString("LastVisited"))
            {
                case "ParqueMindu":
                    transform.position = m_parqueMinduSpawn.position;
                    break;
                default:
                    break;
            }
        }
    }
    void Update()
    {
        // Recebe o input de movimentação
        movement.x = m_joystick.axis.x; // Input.GetAxisRaw("Horizontal");
        //movement.x = Input.GetAxisRaw("Horizontal");
        //movement.y = Input.GetAxisRaw("Vertical");
        movement.y = m_joystick.axis.y; //Input.GetAxisRaw("Vertical");
        m_anim.SetFloat("Horizontal", movement.x);
        if (!SceneManager.GetActiveScene().name.Equals("Raid"))
        {
            m_anim.SetFloat("Vertical", movement.y);
        }
        //isInteracting = Input.GetKey(KeyCode.Space);
        if (Input.GetKeyDown(KeyCode.E))
        {
            Jump();
        }

        if (Input.GetButtonDown("Cancel"))
        {
            m_pauseMenu.gameObject.SetActive(true);
        }
        //print(rb.velocity);
    }

    void FixedUpdate()
    {
        if (!SceneManager.GetActiveScene().name.Equals("Pitfall"))
        { 
            rb.velocity = new Vector2(movement.x * moveSpeed, movement.y * moveSpeed);
        }
        if (SceneManager.GetActiveScene().name.Equals("Raid"))
        {
            rb.velocity = new Vector2(movement.x * moveSpeed, moveSpeed);
            m_anim.SetFloat("Vertical", moveSpeed);
        }
        else
        {
            rb.velocity = new Vector2(movement.x * moveSpeed, rb.velocity.y);
        }
            // Movimenta o personagem com base na direção
        //rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    public void Jump()
    {
        rb.velocity = new Vector2(Vector2.up.x, 17f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Carro"))
        {
            rb.AddForce(collision.collider.GetComponent<CarScript>().Direction * 100f);
            m_balaoCuidado.SetActive(true);
            Coroutiner.WaitForSeconds(1f, () => m_balaoCuidado.SetActive(false));
            AudioManager.instance.PlaySound(m_buzinaSFX);

        }
    }
}
