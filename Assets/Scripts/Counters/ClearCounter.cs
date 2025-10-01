using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearCounter : BaseCounter//, IKitchenOjbectParent
{

    //[SerializeField] KitchenObjectSO kitchenObjectSO;
    //[SerializeField] Transform counterTopPoint;
    //KitchenObject kitchenObj;

    public override void Interact(IKitchenOjbectParent player)
    {

        if (!HasKitchenobject())
        {
            if (player.HasKitchenobject())
            {
                //Player is carrying something
                player.GetKitchenObject().SetKitchenObjectParent(this);
            }
            else
            {
                //player is carrying somthing
            }
        }
        else
        {
            if (player.HasKitchenobject())
            {
                if(player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    //PlateKitchenObject plateKitchenObject = player.GetKitchenObject() as PlateKitchenObject;
                    KitchenObject kitchenObject = GetKitchenObject();
                    if (plateKitchenObject.TryAddIngredient(kitchenObject.GetKitchenObjectSO()))
                    {
                        kitchenObject.DestroySelf();
                    }
                    
                }
                else
                {
                    //player is not carrying plate but something else
                    if(GetKitchenObject().TryGetPlate(out plateKitchenObject))
                    {
                        if (plateKitchenObject.TryAddIngredient(player.GetKitchenObject().GetKitchenObjectSO()))
                        {
                            player.GetKitchenObject().DestroySelf();
                        }
                    }
                }
            }
            else
            {
                //player is not carrying anything
                GetKitchenObject().SetKitchenObjectParent(player);
            }
        }
    }


}
