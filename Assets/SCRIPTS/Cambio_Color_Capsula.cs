using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cambio_Color_Capsula : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value, 0);
    }
    private void OnTriggerExit(Collider other)
    {
        GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value, 0);
    }
}
