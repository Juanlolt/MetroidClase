using System.Resources;
using UnityEngine;

public class FondoParallax : MonoBehaviour
{
    public float cantidadParallax;
    private Transform camara;
    private Vector3 UltimaPosCamara;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camara = Camera.main.transform;
        UltimaPosCamara = camara.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 movimientoFondo = camara.position - UltimaPosCamara;
        transform.position += new Vector3(movimientoFondo.x * cantidadParallax, movimientoFondo.y, 0);
        UltimaPosCamara = camara.position;
    }
}
