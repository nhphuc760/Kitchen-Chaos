using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoveCounterSound : MonoBehaviour
{

    [SerializeField] StoveCounter stoveCounter;
    [SerializeField] AudioSource audioSource;
    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Start()
    {
        stoveCounter.OnStateChanged += StoveCounter_OnStateChanged;
    }

    private void StoveCounter_OnStateChanged(object sender, StoveCounter.OnStateChanedEventArgs e)
    {

        bool isPlaySound = e.state == StoveCounter.State.Frying || e.state == StoveCounter.State.Fried;
        if (isPlaySound)
        {
            audioSource.Play();
        }
        else
        {
            audioSource.Pause();
        }
    }
}

