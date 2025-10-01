using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateCounter : BaseCounter
{
    public event EventHandler OnPlateSpawned;
    public event EventHandler OnPlateRemoved;
    float spawnPlateTimer;
    float spawnPlateTimerMax = 4f;
    int plateSpawnAmount;
    int plateSpawnAmountMax = 4;
    private void Update()
    {
        spawnPlateTimer += Time.deltaTime;
        if(spawnPlateTimer >= spawnPlateTimerMax)
        {
           spawnPlateTimer = 0f;
           if(plateSpawnAmount < plateSpawnAmountMax)
           {
                OnPlateSpawned?.Invoke(this, EventArgs.Empty);
               plateSpawnAmount++;
               
            }
        }

    }
    public override void Interact(IKitchenOjbectParent player)
    {
        if (!player.HasKitchenobject())
        {
            if (plateSpawnAmount > 0)
            {
                plateSpawnAmount--;
                KitchenObject.SpawnKitchenObject(kitchenObjectSO, player);
                OnPlateRemoved?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                //there is no kitchen object on the counter
            }
        }else
        {
            
        }
    }
}
