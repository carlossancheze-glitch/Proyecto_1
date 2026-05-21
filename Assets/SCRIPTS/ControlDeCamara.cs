using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlDeCamara : MonoBehaviour
{
    [SerializeField] private Transform cuboObjetivo;
    [SerializeField] private Vector3 offset = new Vector3(-6f, 7f, -15f);
    [Range(0, 100)][SerializeField] private float velocidadCamara = 0.5f;

    // Update is called once per frame
    void Update()
    {
        Vector3 posicionDeseada = cuboObjetivo.transform.position + offset;
        Vector3 velocidaadSuavizado = Vector3.Lerp(transform.position, posicionDeseada, velocidadCamara);
        transform.position = velocidaadSuavizado;
        transform.LookAt(cuboObjetivo);
    }
}
