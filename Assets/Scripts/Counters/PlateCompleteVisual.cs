using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateCompleteVisual : MonoBehaviour
{
    [SerializeField] PlateKitchenObject plateKitchenObject;
    [Serializable]
    public struct KitchenObjectSO_GameObject
    {
        public KitchenObjectSO kitchenObjectSO;
        public GameObject gameObject;   
    }
    [SerializeField] List<KitchenObjectSO_GameObject> kitchenObjectSO_GameObjectList;
    private void Start()
    {
        plateKitchenObject.OnIngredientAdded += PlateKitchenObject_OnIngredientAdded;
        foreach (KitchenObjectSO_GameObject kOSO in kitchenObjectSO_GameObjectList)
        {
            kOSO.gameObject.SetActive(false);       
        }
    }

    private void PlateKitchenObject_OnIngredientAdded(object sender, PlateKitchenObject.OnIngredientAddedEventArgs e)
    {
        foreach (KitchenObjectSO_GameObject kOSO in kitchenObjectSO_GameObjectList)
        {
            if(kOSO.kitchenObjectSO == e.kitchenObjectSO)
            {
                kOSO.gameObject.SetActive(true);
            }
        }
    }
}
