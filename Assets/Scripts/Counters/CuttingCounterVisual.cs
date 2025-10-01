using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuttingCounterVisual : MonoBehaviour
{

    const string CUT = "Cut";
    [SerializeField] CuttingCounter cuttingCounter;
    Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        
    }

    private void Start()
    {
        cuttingCounter.OnhasProgressChanged += ContainerCounter_OnPlayerGrabbedObject;
    }

    private void ContainerCounter_OnPlayerGrabbedObject(object sender, IHasProgress.OnProgressChangedEventArgs e)
    {
        if(e.progressNormalized == 0f)
        {
            return; // No cutting animation at start or end
        }
        animator.SetTrigger(CUT);
    }
}
