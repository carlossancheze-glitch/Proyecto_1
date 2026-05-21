using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoCubo : MonoBehaviour
{
    float velocidad = 5f;

    // Update is called once per frame
    void Update()
    {
        float movimientoX = Input.GetAxis("Vertical") * velocidad * Time.deltaTime;
        float rotacionY = Input.GetAxis("Horizontal") * velocidad * Time.deltaTime*20f;
        transform.Translate(new Vector3(movimientoX, 0, 0));
        transform.Rotate(new Vector3(0, rotacionY, 0));
    }
}
