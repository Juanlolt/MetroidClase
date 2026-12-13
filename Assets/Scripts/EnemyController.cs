using System.Runtime.CompilerServices;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private SpriteRenderer sprite;
    private Vector3 posInicio, posDestino;
    public Vector3 posFinal;
    private bool movimientoAFin;
    public float velocidad;
    public int daño;

    public Animator animator;

    private void Awake()
    {
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();
        posInicio = transform.position;
        movimientoAFin = true;
    }

    // Update is called once per frame
    void Update()
    {
        MoverEnemigo();
    }

    private void LateUpdate()
    {
        sprite.flipX = !movimientoAFin;
    }

    private void MoverEnemigo()
    {
        posDestino = movimientoAFin ? posFinal : posInicio;
        transform.position = Vector2.MoveTowards(transform.position, posDestino, velocidad * Time.deltaTime);

        if (transform.position == posFinal)
        {
            movimientoAFin = false;
        }
        else if (transform.position == posInicio)
        {
            movimientoAFin = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerController>().QuitarVidas(daño);
            Debug.Log("Jugador Interactuado");
        }
    }



    


}
