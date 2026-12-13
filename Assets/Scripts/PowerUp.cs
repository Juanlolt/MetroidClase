using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public int cantidad;
    GameManagerController GameManager;
    public AudioClip powerupSFX;
    void Start()
    {
        GameManager = GameObject.FindAnyObjectByType<GameManagerController>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.IncrementarPuntos(cantidad);
            other.GetComponent<AudioSource>().PlayOneShot(powerupSFX);
            GameManager.actualizarNumeroPowerUp();
            Destroy(gameObject);
        }
    }
}
