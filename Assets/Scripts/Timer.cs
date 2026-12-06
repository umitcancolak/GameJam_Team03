using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    private int _remainingTime = 15;
    [SerializeField] private float timerStartDelay;
    
    private void Start()
    {
        timerText.text = _remainingTime.ToString();
        StartCoroutine(timerCoroutine());
    }

    private IEnumerator timerCoroutine()
    {
        while (_remainingTime > 0)
        {
            yield return new WaitForSeconds(timerStartDelay);
            _remainingTime--;
            timerText.text = _remainingTime.ToString();   
        }
    }
}
