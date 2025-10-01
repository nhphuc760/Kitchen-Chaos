using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "AudioRef", menuName = "ScriptableObjects/AudioRefSO", order = 6)]
public class AudioRefSO : ScriptableObject
{
    public AudioClip[] chop;
    public AudioClip[] failed;
    public AudioClip[] succes;
    public AudioClip[] footStep;
    public AudioClip[] objectDrop;
    public AudioClip[] objectPickup;
    public AudioClip stoveSizzle;
    public AudioClip[] trash;
    public AudioClip[] warning;
}
