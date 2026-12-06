using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;

public class MenuText : MonoBehaviour
{
    public TMP_Text text;
    public float delay = 5f;
    private float _letterSpeed;
    [SerializeField] AudioSource audioSource;
    [SerializeField] private int audioDuration;
    [SerializeField] private float textCharacterNumber;
    private string _activeScene;
    private static HashSet<string> _activeScenes = new HashSet<string>();

    public static void ResetNarrative()
    {
        _activeScenes.Clear();
    }
    
    void Start()
    {
        _activeScene = SceneManager.GetActiveScene().name;
        _letterSpeed = audioDuration / textCharacterNumber;
        StartCoroutine(ShowText());
    }

    IEnumerator ShowText()
    {
        if (_activeScenes.Contains(_activeScene))
        {
            text.enabled = true;
            yield break;
        }
        
        yield return new WaitForSeconds(delay);
        audioSource.Play();
        text.maxVisibleCharacters = 0;
        text.enabled = true;
        text.ForceMeshUpdate();
        
        _activeScenes.Add(_activeScene);
        
        int total = text.textInfo.characterCount;
        
        for (int i = 1; i <= total; i++)
        {
            text.maxVisibleCharacters = i;
            yield return new WaitForSeconds(_letterSpeed);
        }
    }
}
