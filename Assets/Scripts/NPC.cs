using System.Collections;
using UnityEngine;

public class NPC : MonoBehaviour
{
    [SerializeField] private float walkDelay;
    [SerializeField] private float speed;
    private bool _isWalking;
    private Rigidbody2D _rb;
    [SerializeField] private float destroyDuration;
    
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _isWalking = false;
        StartCoroutine(Walk());
    }

    private IEnumerator Walk()
    {
        yield return new WaitForSeconds(walkDelay);
        _isWalking = true;
    }

    
    void Update()
    {
        if (_isWalking)
        {
            _rb.linearVelocity = new Vector2(gameObject.transform.position.x * speed, _rb.linearVelocity.y);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Gate"))
        {
            Destroy(gameObject, destroyDuration);
        }
    }
}
