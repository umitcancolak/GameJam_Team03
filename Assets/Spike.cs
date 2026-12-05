using UnityEngine;
using UnityEngine.SceneManagement;

public class Spike : MonoBehaviour
{
    public bool isTrampoline;      
    public float jumpForce = 25f;  

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            if (isTrampoline)
            {
                Rigidbody2D rb = other.GetComponent<Rigidbody2D>();

                
                if (rb.linearVelocity.y < 0)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                    GetComponent<Animator>().Play("SpikeIdle", 0, 0f);
                }
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}