using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameStartCountDownUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI countDownText;
    private void Start()
    {
        GameManager.Ins.OnStateChanged += GameManager_OnStateChanged;
        Hide();
    }

    private void Update()
    {
        countDownText.text = Mathf.Ceil( GameManager.Ins.GetCountDownTimer()).ToString();
    }

    private void GameManager_OnStateChanged(object sender, EventArgs e)
    {
        if (GameManager.Ins.isCountDownToStartActive())
        {
            Show();
        }
        else
        {
            Hide();
        }
    }

    private void Hide()
    {
       gameObject.SetActive(false);
    }

    private void Show()
    {
       gameObject.SetActive(true);
        
    }

    

}
