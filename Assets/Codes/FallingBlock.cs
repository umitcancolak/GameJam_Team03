using System;
using UnityEngine;

public class FallingBlock : MonoBehaviour
{
    public bool willFall = true;
    Rigidbody2D rb;

    void Awake()
    {
        rb =  GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
    }

    public void Fall()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        Destroy(gameObject, 5f);
    }
}
