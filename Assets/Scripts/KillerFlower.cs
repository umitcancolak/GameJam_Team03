using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KillerFlower : MonoBehaviour
{
    public float trapTime = 1f;
    GameObject trappedPlayer;
    Rigidbody2D playerBody;
    Animator animator;
    private readonly float _respawnDelay = 0.5f;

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

    public void OnAttackEvent()
    {
        StartCoroutine(loadScene());
    }

    private IEnumerator loadScene()
    {
        yield return new WaitForSeconds(_respawnDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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

  