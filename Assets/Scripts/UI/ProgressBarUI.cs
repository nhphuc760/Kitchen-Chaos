using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBarUI : MonoBehaviour
{
    [SerializeField] Image progressUI;
    [SerializeField] GameObject hasProgress;

    IHasProgress IhasProgress;

    private void Start()
    {
        IhasProgress = hasProgress.GetComponent<IHasProgress>();
        if(IhasProgress == null)
        {
            Debug.LogError("ProgressBarUI requires a component that implements IHasProgress on the hasProgress GameObject.");
        
        }
        IhasProgress.OnhasProgressChanged += HasProgress_OnhasProgressChanged;
        progressUI.fillAmount = 0f;
        Hide();
    }

    private void HasProgress_OnhasProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e)
    {
        progressUI.fillAmount = e.progressNormalized;
        if(e.progressNormalized == 0f || e.progressNormalized == 1f)
        {
            Hide();
        }
        else
        {
            Show();
        }
    }

    void Show()
    {
        gameObject.SetActive(true);
    }

    void Hide()
    {
        gameObject.SetActive(false);
    }
}

