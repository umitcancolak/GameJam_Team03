using UnityEngine;

public class TeleportFlower : MonoBehaviour
{
    public Transform destination;  
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            animator.SetTrigger("Attack");                     
            other.transform.position = destination.position;   
        }
    }
}