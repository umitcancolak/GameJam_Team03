using UnityEngine;

public class TeleportFlower : MonoBehaviour
{
    public Transform destination;   
    public float delay = 0.3f;      

    Animator animator;
    GameObject player;
    Rigidbody2D playerBody;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && player == null)
        {
            player = other.gameObject;
            playerBody = player.GetComponent<Rigidbody2D>();
            playerBody.simulated = false;       
            animator.SetTrigger("Attack");      
            Invoke("Teleport", delay);          
        }
    }

    void Update()
    {
        
        if (player != null)
        {
            player.transform.position = transform.position;
        }
    }

    void Teleport()
    {
        player.transform.position = destination.position;
        playerBody.simulated = true;            
        player = null;
    }
}