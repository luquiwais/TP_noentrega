using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float alturaSalto = 5f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Salta cuando apretás espacio
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Hace subir al player solamente en Y
            rb.velocity = new Vector3(
                rb.velocity.x,
                alturaSalto,
                rb.velocity.z
            );
        }
    }
}
