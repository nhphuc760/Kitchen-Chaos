using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Player : MonoBehaviour, IKitchenOjbectParent
{
    [SerializeField] float speed = 5f;
    [SerializeField] float radius = 0.5f;
    [SerializeField] float height = 2f;
    [SerializeField] LayerMask counterLayerMasks;
    [SerializeField] Transform kitchenObjectHoldPoint;
    public event EventHandler<OnSelectedCounterChangedEventArgs> OnSeletedCounterChanged;
    public event EventHandler OnPikedSomething;
    public static Player Ins;
    bool isWalking;
    public class OnSelectedCounterChangedEventArgs : EventArgs
    {
        public BaseCounter selectCounter;
        public OnSelectedCounterChangedEventArgs(BaseCounter obj) 
        {
            selectCounter = obj;
        }
    }
    KitchenObject kitchenObj;
    Vector3 lastInteraction;
    BaseCounter seletedCounter;
    private void Awake()
    {
        if (Ins == null)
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
        GameInput.Ins.OnInteractAction += Ins_OnInteractAction;
        GameInput.Ins.OnCuttingAction += Ins_OnCuttingAction;
    }

    private void Ins_OnCuttingAction(object sender, EventArgs e)
    {
        if(!GameManager.Ins.isGamePlaying())
        {
            return;
        }
        if (seletedCounter != null)
        {
            seletedCounter.InteracAlternate(this);
        }
    }

    private void Ins_OnInteractAction(object sender, System.EventArgs e)
    {
        if (!GameManager.Ins.isGamePlaying()) return;
        if(seletedCounter != null)
        {
            seletedCounter.Interact(this);
        }
    }

    private void Update()
    {
        
        HandleInteraction();
        HandleMove();

    }


    void HandleInteraction()
    {
        Vector3 direct = GameInput.Ins.GetMovementVectorNormalize();
        if (direct != Vector3.zero)
        {
            lastInteraction = direct;
        }
        float interacDistance = 2f;
        if (Physics.Raycast(transform.position + Vector3.up, lastInteraction, out RaycastHit rayCastHit, interacDistance, counterLayerMasks))
        {
            if (rayCastHit.transform.TryGetComponent(out BaseCounter clearCounter))
            {
                if (clearCounter != seletedCounter){
                    SetSelectedCounter(clearCounter);
                }
            }
            else{
                SetSelectedCounter(null);
            }

        }
        else {
            SetSelectedCounter(null);
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Vector3 top = transform.position + Vector3.up * (height - radius);
        Vector3 bot = transform.position + Vector3.up * (radius + 0.2f);
        Gizmos.DrawWireSphere(top, radius);
        Gizmos.DrawWireSphere (bot, radius);
        Gizmos.DrawLine(top + Vector3.forward * radius, bot + Vector3.forward * radius);
        Gizmos.DrawLine(top - Vector3.forward * radius, bot - Vector3.forward * radius);
        Gizmos.DrawLine(top + Vector3.right * radius, bot + Vector3.right * radius);
        Gizmos.DrawLine(top - Vector3.right * radius, bot - Vector3.right * radius);
    }
    p
    void HandleMove()
    {
        Vector3 direct = GameInput.Ins.GetMovementVectorNormalize();
        if (direct == Vector3.zero) { isWalking = false; return; }
       float moveDistance = speed * Time.deltaTime;
        float rotaSpeed = 10f;
        transform.forward = Vector3.Slerp(transform.forward, direct, Time.deltaTime * rotaSpeed);
        
        bool canMove = !Physics.CapsuleCast(transform.position + Vector3.up * (height - radius),
                                            transform.position + Vector3.up * (radius + 0.2f), radius,
                                            direct,
                                            out RaycastHit hitInfo,
                                            moveDistance);
       

         if (!canMove)
        {
      
            Vector3 directX = new Vector3(direct.x, 0, 0);
            canMove = !Physics.CapsuleCast(transform.position + Vector3.up * (height - radius),
                                            transform.position + (Vector3.up * radius), radius,
                                            directX,
                                            moveDistance);
            if (canMove){
                direct = directX;
            }
            else
            {
                //cannot move only x
                Vector3 directZ = new Vector3(0, 0, direct.z);
                canMove = !Physics.CapsuleCast(transform.position + Vector3.up * (height - radius),
                                                transform.position + (Vector3.up * radius), radius,
                                                directZ,
                                                moveDistance);
                if (canMove) direct = directZ;
                else
                {
                    isWalking = false;
                }
                
            }
        }
        if (canMove){
            isWalking = true;
            transform.position += direct * moveDistance;
        }
    }

    void SetSelectedCounter(BaseCounter counter)
    {
        
        seletedCounter = counter;
        OnSeletedCounterChanged?.Invoke(this, new OnSelectedCounterChangedEventArgs(seletedCounter));
        
    }

    public Transform GetKitchenObjectFollowTransform()
    {
        return kitchenObjectHoldPoint;
    }

    public void SetKitchenObject(KitchenObject obj)
    {
        this.kitchenObj = obj;
        if(obj != null)
        {
           
            OnPikedSomething?.Invoke(this, EventArgs.Empty);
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

    public bool IsWalking()
    {
        return isWalking;
    }
}
