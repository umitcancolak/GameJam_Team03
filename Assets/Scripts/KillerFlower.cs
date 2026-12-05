using UnityEngine;

public class KillerFlower : MonoBehaviour
{
    public float trapTime = 1f;
    GameObject trappedPlayer;
    Rigidbody2D playerBody;

    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && trappedPlayer == null)
        {
            trappedPlayer = other.gameObject;
            playerBody = trappedPlayer.GetComponent<Rigidbody2D>();
            playerBody.simulated = false;
            
            animator.SetTrigger("Attack");

            Invoke("KillPlayer", trapTime);
        }

    }

    void Update()
    {
        if (trappedPlayer != null)
        {
            trappedPlayer.transform.position = transform.position;
        }
    }

    void KillPlayer()
    {
        playerBody.simulated = true;
        trappedPlayer.SetActive(false);

        trappedPlayer = null;
    }
}

  