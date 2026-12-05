using UnityEngine;
using UnityEngine.SceneManagement;

public class Spike : MonoBehaviour
{
    public bool isTrampoline;
    public float jumpForce = 15f;



    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            if (isTrampoline)
            {
                Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                Debug.Log("Touched spike, trampoline = " + isTrampoline);
            }
            else 
            { 
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }



}
