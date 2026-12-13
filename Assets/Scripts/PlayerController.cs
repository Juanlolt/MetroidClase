using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D rb;
    public float velocidad;
    public SpriteRenderer playerSprite;
    public float fuerzaSalto = 8f;
    public bool vulnerable = true;
    public GameObject projectil;
    private Collider2D colliderPlayer;
    public Animator animator;
    GameManagerController GameManager;
    public AudioClip saltoSFX, vidaSFX;
    private AudioSource audioScource;
    private int ShootingAnimCount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioScource = GetComponent<AudioSource>();
        colliderPlayer = GetComponent<Collider2D>();
    }
    void Start()
    {
        GameManager = GameObject.FindAnyObjectByType<GameManagerController>();
        playerSprite = GetComponentInChildren<SpriteRenderer>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float inputHorizontal = leerInputHorizontal();
        

        //rb.MoveRotation( direccion * 180f); //En 2D para cambiar la rotación se debe cambiar la visualización del sprite (cambiar la imagen, no la rotación real)
        //Cambiamos la rotación del SPRITE
        rb.linearVelocity = new Vector2(inputHorizontal * velocidad, rb.linearVelocity.y);
        //Esto tiene que ser así SÍ O SÍ, no lo podemos hacer  con un ternario siempre se quedaría mirando por un lado en vez de guardarse su ultimo giro
        

        //saltar
        
    }

    private void Update()
    {
        bool espacioPulsado = leerEspacio();
        bool shiftPulsado = leerShift();
       
        if (espacioPulsado)
        {
            Debug.Log("Salta personaje");

            if (TocandoSuelo())
            {
                rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
                audioScource.PlayOneShot(saltoSFX);
            }
        }
        if (shiftPulsado && TocandoSuelo())
        {
            Instantiate(projectil, new Vector2(transform.position.x, transform.position.y + 0.2f), Quaternion.identity);
            ShootingAnimCount = 100;
        }

        AnimarJugador();
    }

    private void LateUpdate()
    {
        if (rb.linearVelocity.x < 0) playerSprite.flipX = true;
        else if (rb.linearVelocity.x > 0) playerSprite.flipX = false;
        
        if (gameObject.transform.position.y <= -40)
        {
            
            transform.position = new Vector2(transform.position.x, 50f);
            
        }
    }

    private bool leerShift()
    {
        return Keyboard.current != null && Keyboard.current.shiftKey.wasPressedThisFrame;
    }
    private bool leerEspacio()
    {
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
    }

    private float leerInputHorizontal()
    {
        float direccion = 0f;
        //Teclado
        Keyboard teclado = Keyboard.current;
        if (teclado != null)
        {
            if (teclado.leftArrowKey.isPressed || teclado.aKey.isPressed)
            {

                direccion -= 1f;
            }
            if (teclado.rightArrowKey.isPressed || teclado.dKey.isPressed)
            {

                direccion += 1f;
            }
            
        }
        
        //Mando
        Gamepad mando = Gamepad.current;
        if (mando != null && Mathf.Abs(mando.leftStick.x.ReadValue()) > 0.1f)
        {
            direccion = mando.leftStick.x.ReadValue();
        }
        return direccion;
    }

    private bool TocandoSuelo()
    {
        Vector2 origen = new Vector2(colliderPlayer.bounds.center.x, colliderPlayer.bounds.min.y - 0.02f);
        RaycastHit2D toca = Physics2D.Raycast(transform.position + new Vector3(0f, -2f, 0f), Vector2.down, 0.2f);
        return toca.collider != null;
    }
    private bool ShootingRN()
    {
        if (ShootingAnimCount > 0)
        {
            return true;
        }
        else
        {
            return false;
        }

        
    }
    private void AnimarJugador()
    {
        ShootingAnimCount--;
        animator.SetBool("Shooting", ShootingRN());
        animator.SetBool("Saltando", !TocandoSuelo());
        if (Math.Abs(rb.linearVelocity.x) > 0)
        {
            animator.SetBool("Movimiento", true);
        }
        else
        {
            animator.SetBool("Movimiento", false);

        }

    }

    public void QuitarVidas(int vidasfuera)
    {
        if (vulnerable)
        {
            vulnerable = false;
            GameManager.vidas -= vidasfuera;
            GameManager.actualizarVidas();
            if (GameManager.vidas == 0) GameManager.FinalJuego();
            Invoke("HacerVulnerable", 1f);
            playerSprite.color = Color.red;
            audioScource.PlayOneShot(vidaSFX);

        }
        else
        {
            HacerVulnerable();
        }
    }
    private void HacerVulnerable()
    {
        vulnerable = true;
        playerSprite.color = Color.white;

    }
    /*private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            vidas--;
            if (vidas <= 0)
            {
                Debug.Log("GameOver");
            }
        }
    }*/
}