using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectedCounterVisual : MonoBehaviour
{
    [SerializeField] BaseCounter baseCounter;
    [SerializeField] GameObject[] visualGameObject;
     
    private void Start()
    {
        Player.Ins.OnSeletedCounterChanged += Player_OnSeletedCounterChanged;
    }
    private void Player_OnSeletedCounterChanged(object sender, Player.OnSelectedCounterChangedEventArgs e)
    {

        if (e.selectCounter == baseCounter)
        {
            Show();
        }
        else
            Hide();

    }

    void Show()
    {
        foreach(GameObject visual in visualGameObject)
        {
            visual.SetActive(true);
        }
        
    }
    void Hide()
    {
        foreach (GameObject visual in visualGameObject)
        {
            visual.SetActive(false);
        }
       
    }
}
