using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    
    public event EventHandler OnInteractAction;
    public event EventHandler OnCuttingAction;
    public static GameInput Ins;
    PlayerInputActions inputActions;

    private void Awake()
    {
        if (Ins == null)
            Ins = this;
        else
            Destroy(gameObject);

     inputActions = new PlayerInputActions();
        inputActions.Player.Enable();
        inputActions.Player.Move.Enable();
        inputActions.Player.Interact.performed += Interact_performed;
        inputActions.Player.Cutting.performed += Cutting_performed;
        
    }

    private void Cutting_performed(InputAction.CallbackContext context)
    {
       OnCuttingAction?.Invoke(this, EventArgs.Empty);
    }

    private void Interact_performed(InputAction.CallbackContext obj)
    {
        OnInteractAction?.Invoke(this, EventArgs.Empty);
    }

    public  Vector3 GetMovementVectorNormalize()
    {
        Vector2 input = inputActions.Player.Move.ReadValue<Vector2>();
        return new Vector3(input.x, 0f, input.y).normalized;
        
    }
}
