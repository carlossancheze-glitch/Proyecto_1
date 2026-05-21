using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjetivoEsfera : MonoBehaviour
{
    [Header("Cambio de Ubicacion")]
    [Tooltip("Esta variable sirve para cambiar la ubicacion original del objeto")]
    [SerializeField]private Vector3 cambioDeUbicacion = new Vector3(0, 0, 0);
    [Header("Cambio de Color")]
    [Tooltip("En estas 3 variables podemos hacer el cambio de color")]
    [Range(0, 255)] public float colorRojo = 255;
    [Range(0, 255)] public float colorVerde = 255;
    [Range(0, 255)] public float colorAzul = 255;

    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Transform>().transform.localPosition = cambioDeUbicacion;
        GetComponent<Renderer>().material.color = new Color(colorRojo, colorVerde, colorAzul, 0);
    }
    private void OnTriggerEnter(Collider other)
    {
        float rango = 15f;
        GetComponent<Transform>().transform.localPosition = new Vector3(Random.value * rango, 0.5f, Random.value*rango);
        GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value, Random.value);
    }

}
