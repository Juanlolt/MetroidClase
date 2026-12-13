using Unity.VisualScripting;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Rigidbody2D rb;
    private Collider2D colliderProjectile;

    public float velocidad = 5f;
    private float direccion;
    private PlayerController player;
    public Animator animator;
    public AudioClip ShootSFX, HitSFX;
    private AudioSource audioScource;

    private void Awake()
    {
        audioScource = GetComponent<AudioSource>();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        colliderProjectile = GetComponent<Collider2D>();
        player = GameObject.FindAnyObjectByType<PlayerController>();

        audioScource.PlayOneShot(ShootSFX);

        if (player.playerSprite.flipX == false)
        {
            direccion = 1;
        }
        else
        {
            direccion = -1;
        }
        //direccion = player.rb.linearVelocityX / Mathf.Abs(player.rb.linearVelocityX);

        Invoke("destroySelf", 3);

    }

    // Update is called once per frames
    void Update()
    {
        rb.linearVelocity = new Vector2(direccion * velocidad, rb.linearVelocityY);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Projectile") || other.gameObject.CompareTag("powerup")) 
        {

        }
        else if (other.gameObject.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);
            audioScource.PlayOneShot(HitSFX);
            destroySelf();
        }
        else
        {
            destroySelf();
        }

        

    }
    private void destroySelf()
    {
        velocidad = 0f;
        animator.SetTrigger("Destroying");
        Invoke("destroying", 0.5f);

    }

    private void destroying()
    {
        Destroy(gameObject);

    }
}
