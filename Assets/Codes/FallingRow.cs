using UnityEngine;
using System.Collections;
using System.Linq;

public class FallingRow : MonoBehaviour
{
    public float delaybetween = 0.3f;
    private bool started;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (started || !other.CompareTag("Player")) return;
        started = true;
        StartCoroutine(DropBlocks());
    }

    IEnumerator DropBlocks()
    {
        var blocks = GetComponentsInChildren<FallingBlock>().OrderBy(b => b.transform.position.x);

        foreach (var b in blocks)
            
        {
            if (b.willFall)
            {
                b.Fall();
                yield return new WaitForSeconds(delaybetween);
            }
        }
    }
}
