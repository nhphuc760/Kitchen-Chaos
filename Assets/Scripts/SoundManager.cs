using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Ins { get; private set; }
    [SerializeField] AudioRefSO audioRefSO;
    private void Awake()
    {
        if(Ins == null)
        {
            Ins = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    private void Start()
    {
        DeliveryManager.Ins.OnRecipeSucces += DeliveryManager_OnRecipeSucces;
        DeliveryManager.Ins.OnRecipeFailed += DeliveryManager_OnRecipeFailed;
        CuttingCounter.OnAnyCut += CuttingCounter_OnAnyCut;
        Player.Ins.OnPikedSomething += Ins_OnPikedSomething;
        BaseCounter.OnAnyObjectPlaced += BaseCounter_OnAnyObjectPlaced;
        TrashCounter.OnAnyObjectTrashed += TrashCounter_OnAnyObjectTrashed;
    }

    private void TrashCounter_OnAnyObjectTrashed(object sender, EventArgs e)
    {
        TrashCounter trashCounter = sender as TrashCounter;
        PlaySound(audioRefSO.trash, trashCounter.transform.position);
    }

    private void BaseCounter_OnAnyObjectPlaced(object sender, EventArgs e)
        
    {
        BaseCounter baseCounter = sender as BaseCounter;
        PlaySound(audioRefSO.objectDrop, baseCounter.transform.position);
    }

    private void Ins_OnPikedSomething(object sender, EventArgs e)
    {
        PlaySound(audioRefSO.objectPickup, Player.Ins.transform.position);
    }

    private void CuttingCounter_OnAnyCut(object sender, EventArgs e)
    {
        CuttingCounter cuttingCounter = sender as CuttingCounter;
        PlaySound(audioRefSO.chop, cuttingCounter.transform.position);
    }

    private void DeliveryManager_OnRecipeFailed(object sender, EventArgs e)
        
    {
       
        PlaySound(audioRefSO.failed, DeliverCoutner.Ins.transform.position);
    }

    private void DeliveryManager_OnRecipeSucces(object sender, EventArgs e)
    {
        PlaySound(audioRefSO.succes, DeliverCoutner.Ins.transform.position);
    }

    void PlaySound(AudioClip audioClip, Vector3 position, float volume = 1f)
    {
        AudioSource.PlayClipAtPoint(audioClip, position, volume);
    }

    void PlaySound(AudioClip[] audioClip, Vector3 position, float volume = 1f)
    {
        AudioSource.PlayClipAtPoint(audioClip[UnityEngine.Random.Range(0, audioClip.Length)], position, volume);
    }


    public void PlayFootStepSound(Vector3 position, float volume = 1f)
    {
        AudioSource.PlayClipAtPoint(audioRefSO.footStep[UnityEngine.Random.Range(0, audioRefSO.footStep.Length)], position);
    }   
}
