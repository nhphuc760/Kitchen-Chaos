using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CuttingCounter;

public class StoveCounter : BaseCounter, IHasProgress
{
    [SerializeField] private FryingRecipeSO[] fryingRecipeSOArray;
    [SerializeField] private BurningRecipeSO[] burningRecipeSOArray;
    float fryingTimer = 0f;
    float burningTimer = 0f;
    FryingRecipeSO fryingRecipeSO;
    BurningRecipeSO burningRecipeSO;
    public event EventHandler<OnStateChanedEventArgs> OnStateChanged;
    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnhasProgressChanged;

    public class OnStateChanedEventArgs : EventArgs {
        public State state;
        public OnStateChanedEventArgs(State state)
        {
            this.state = state;
        }
    }

   public enum State
    {
               Idle,
        Frying,
        Fried,
        Burned
    }


    State state;

    private void Start()
    {
         state = State.Idle;
    }
    private void Update()
    {
        if (HasKitchenobject())
        {
            switch (state)
            {
                case State.Idle:
                    
                    break;
                case State.Frying:
                    fryingTimer += Time.deltaTime;
                    OnhasProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs { progressNormalized = fryingTimer / fryingRecipeSO.fryingTimerMax });
                    if (fryingTimer > fryingRecipeSO.fryingTimerMax)
                    {
                    
                        GetKitchenObject().DestroySelf();
                        KitchenObject.SpawnKitchenObject(fryingRecipeSO.output, this);
                        burningRecipeSO = GetBurningRecipeSOWithInput(fryingRecipeSO.output);
                        state = State.Fried;
                        burningTimer = 0f;
                        OnStateChanged?.Invoke(this, new OnStateChanedEventArgs(state));
                    }
                    break;
                case State.Fried:
                    burningTimer += Time.deltaTime;
                    OnhasProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs { progressNormalized = burningTimer / burningRecipeSO.burningTimerMax });
                    if (burningTimer > burningRecipeSO.burningTimerMax)
                    {

                        GetKitchenObject().DestroySelf();
                        KitchenObject.SpawnKitchenObject(burningRecipeSO.output, this);
                        state = State.Burned;
                        OnStateChanged?.Invoke(this, new OnStateChanedEventArgs(state));
                    }
                    break;
                case State.Burned:
                    break;
            }


        }
    }
    public override void Interact(IKitchenOjbectParent player)
    {

        if (!HasKitchenobject())
        {
            if (player.HasKitchenobject())
            {
                if (HasRecipeWithInput(player.GetKitchenObject().GetKitchenObjectSO()))
                {
                    player.GetKitchenObject().SetKitchenObjectParent(this);

                    fryingRecipeSO = GetFryingRecipeSOWithInput(GetKitchenObject().GetKitchenObjectSO());
                    
                    fryingTimer = 0f;
                    
                    OnhasProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs { progressNormalized = 0f });
                    state = State.Frying;
                    OnStateChanged?.Invoke(this, new OnStateChanedEventArgs(state));
                }
                //Player is carrying something

                //if (HasRecipeWithInput(player.GetKitchenObject().GetKitchenObjectSO()))
                //{
                //    player.GetKitchenObject().SetKitchenObjectParent(this);

                //    fryingRecipeSO = GetFryingRecipeSOWithInput(GetKitchenObject().GetKitchenObjectSO());
                //    state = State.Frying;
                //    fryingTimer = 0f;

                //}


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
                //player is carrying something  
                if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    //PlateKitchenObject plateKitchenObject = player.GetKitchenObject() as PlateKitchenObject;
                    KitchenObject kitchenObject = GetKitchenObject();
                    if (plateKitchenObject.TryAddIngredient(kitchenObject.GetKitchenObjectSO()))
                    {
                        kitchenObject.DestroySelf();
                        OnhasProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs { progressNormalized = 0f });
                        state = State.Idle;
                        OnStateChanged?.Invoke(this, new OnStateChanedEventArgs(state));
                    }

                }
            }
            else
            {
                //player is not carrying anything
                GetKitchenObject().SetKitchenObjectParent(player);
                OnhasProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs { progressNormalized = 0f });
                state = State.Idle;
                OnStateChanged?.Invoke(this, new OnStateChanedEventArgs(state));
                
            }
        }
    }
    bool HasRecipeWithInput(KitchenObjectSO inputkitchenObjectSO)
    {
        FryingRecipeSO fryingRecipeSO = GetFryingRecipeSOWithInput(inputkitchenObjectSO);
        return fryingRecipeSO != null;
    }

    KitchenObjectSO GetOutputForInput(KitchenObjectSO inputKitchenObject)
    {
        FryingRecipeSO fryingRecipeSO = GetFryingRecipeSOWithInput(inputKitchenObject);
        if (fryingRecipeSO != null)
        {
            return fryingRecipeSO.output;
        }
        else
        {
            return null;
        }
    }

    BurningRecipeSO GetBurningRecipeSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (BurningRecipeSO recipe in burningRecipeSOArray)
        {
            if (recipe.input == inputKitchenObjectSO)
            {
                return recipe;
            }
        }
        return null;
    }


    FryingRecipeSO GetFryingRecipeSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (FryingRecipeSO recipe in fryingRecipeSOArray)
        {
            if (recipe.input == inputKitchenObjectSO)
            {
                return recipe;
            }
        }
        return null;
    }
    IEnumerator HandleFryTimer(FryingRecipeSO fryingRecipeSO)
    {
        yield return new WaitForSeconds(fryingRecipeSO.fryingTimerMax);

    }
}
