using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseCounter : MonoBehaviour, IKitchenOjbectParent
{
    [SerializeField] protected KitchenObjectSO kitchenObjectSO;
    [SerializeField] protected Transform counterTopPoint;
    protected KitchenObject kitchenObj;

    public static event EventHandler OnAnyObjectPlaced;

    public Transform GetKitchenObjectFollowTransform()
    {
        return counterTopPoint;
    }

    public void SetKitchenObject(KitchenObject obj)
    {
        this.kitchenObj = obj;
        if(obj != null)
        {
            OnAnyObjectPlaced?.Invoke(this, EventArgs.Empty);
        }
    }

    public KitchenObject GetKitchenObject()
    {
        return kitchenObj;
    }
    public void ClearKitchenObject()
    {
        kitchenObj = null;
    }
    public bool HasKitchenobject()
    {
        return kitchenObj != null;
    }

    public virtual void Interact(IKitchenOjbectParent player)
    {

        //if (kitchenObj == null)
        //{
        //    Transform kitchenObjectTransform = Instantiate(kitchenObjectSO.prefab, counterTopPoint);
        //    kitchenObjectTransform.GetComponent<KitchenObject>().SetKitchenObjectParent(this);
        //}
        //else
        //{

        //    kitchenObj.SetKitchenObjectParent(player);
        //}
    }

    public virtual void InteracAlternate(IKitchenOjbectParent player)
    {

    }
}
