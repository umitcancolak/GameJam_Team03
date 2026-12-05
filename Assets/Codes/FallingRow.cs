using UnityEngine;
using System.Collections;
using System.Linq;

public class FallingRow : MonoBehaviour
{
    public float delaybetween = 0.3f;
    private bool start;

    void onTriggerEnter(Collider2D other)
    {
        if (start || !other.CompareTag("Player")) return;
        start = true;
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
