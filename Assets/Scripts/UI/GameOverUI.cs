using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI recipesDeliveredText;
    private void Start()
    {
        GameManager.Ins.OnStateChanged += Delivery_OnSuccessfullRecipe;
        Hide();
    }

    

    private void Delivery_OnSuccessfullRecipe(object sender, EventArgs e)
    {
        if (GameManager.Ins.IsGameOver())
        {
            Show();
            recipesDeliveredText.text = DeliveryManager.Ins.GetSuccessfullRecipeAmount().ToString();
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
