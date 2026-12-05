using UnityEngine;
using System.Collections;
using TMPro;

public class MenuText : MonoBehaviour
{
    public TMP_Text text;
    public float delay = 5f;
    public float letterSpead = 0.05f;
    void Start()
    {
        StartCoroutine(ShowText());
    }

    IEnumerator ShowText()
    {
        yield return new WaitForSeconds(delay);
        text.maxVisibleCharacters = 0;
        text.enabled = true;
        text.ForceMeshUpdate();
        int total = text.textInfo.characterCount;

        for (int i = 1; i <= total; i++)
        {
            text.maxVisibleCharacters = i;
            yield return new WaitForSeconds(letterSpead);
        }
    }
}
