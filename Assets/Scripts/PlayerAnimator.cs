using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] Animator animator;

    const string IS_WALKING = "IsWalking";

    private void Awake()
    {
        if(animator == null)
            animator = GetComponent<Animator>();
    }
    private void Update()
    {
        Vector3 input = GameInput.Ins.GetMovementVectorNormalize();
        animator.SetBool(IS_WALKING, input != Vector3.zero);
    }
}
