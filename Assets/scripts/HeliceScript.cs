using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class HeliceScript : MonoBehaviour
{
    // Start is called before the first frame update
    public float velocidadRotacion = 100f;
    public Transform elice;
    
    void Start()
    {

    }


    // Update is called once per frame
    void Update()
    {
       elice.Rotate(0, velocidadRotacion * Time.deltaTime, 0);
    }
    void OnCollisionEnter(Collision col)
    {
        Debug.Log(gameObject.name + " colisionó con el varbudo " + col.gameObject.name);
        if(col.gameObject.name == "player"){
         Destroy(col.gameObject);
        }
    }
    void OnTriggerEnter(Collider other) 
    {
    if(other.gameObject.name == "contadorDeVueltas")
    {
        velocidadRotacion += 50f;
        Debug.Log("Aumentó la velocidad a: " + velocidadRotacion);
    }
}
}
