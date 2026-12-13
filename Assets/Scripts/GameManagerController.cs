using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerController : MonoBehaviour
{
    public int puntuacion;
    public int vidas = 3;
    public GameObject jugador;
    public int tiempoNivel;
    [SerializeField] private HudController HUD;

    public string NivelSiguiente;

    private AudioSource audiosource;

    private void Awake()
    {
        audiosource = GetComponent<AudioSource>();

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        puntuacion = 0;
        HUD.setTiempoTexto(tiempoNivel);
        HUD.setVidasTexto(vidas);
        HUD.setPowerUpsTexto(GameObject.FindGameObjectsWithTag("powerup").Length);
        InvokeRepeating("actualizarTiempo", 0f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
    }


    public void IncrementarPuntos(int puntos)
    {
        puntuacion += puntos;
        Debug.Log("NUEVA PUNTUACION [" + puntuacion + "]");

    }

    public void actualizarNumeroPowerUp()
    {
        HUD.setPowerUpsTexto(GameObject.FindGameObjectsWithTag("powerup").Length-1);

        if (GameObject.FindGameObjectsWithTag("powerup").Length <= 1)
        {
            ganarJuego();
        }

    }
    public void actualizarVidas()
    {
        HUD.setVidasTexto(vidas);

    }

    public void actualizarTiempo()
    {
        if (tiempoNivel == 0)
        {
            FinalJuego();
        }
        else tiempoNivel--;
    
        HUD.setTiempoTexto(tiempoNivel);

        
    }



    public void FinalJuego()
    {
        SceneManager.LoadScene("FinDeJuego");

    }

    public void ganarJuego()
    {
        SceneManager.LoadScene(NivelSiguiente);
    }

}
