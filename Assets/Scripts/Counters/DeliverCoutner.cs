using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliverCoutner : BaseCounter
{
    public static DeliverCoutner Ins { get; private set; }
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
    public override void Interact(IKitchenOjbectParent player)
    {
        if (player.HasKitchenobject())
        {
            if(player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
            {
                DeliveryManager.Ins.DeliverRecipe(plateKitchenObject);
                plateKitchenObject.DestroySelf();
            }
        }
    }
}
