using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoveCounterVisual : MonoBehaviour
{
    [SerializeField] GameObject particleGameObjects;
    [SerializeField] GameObject stoveOnGameOjbect;
    [SerializeField] StoveCounter stoveCounter;
    private void Start()
    {
        stoveCounter.OnStateChanged += StoveCounter_OnStateChanged;
    }

    private void StoveCounter_OnStateChanged(object sender, StoveCounter.OnStateChanedEventArgs e)
    {
        bool isVisual = e.state != StoveCounter.State.Idle && e.state != StoveCounter.State.Burned;
        if(isVisual)
        {
            Show();
        }
        else
        {
            Hide();
        }

    }


    void Show()
    {
        particleGameObjects.SetActive(true);
        stoveOnGameOjbect.SetActive(true);
    }
    void Hide()
    {
        particleGameObjects.SetActive(false);
        stoveOnGameOjbect.SetActive(false);
    }
}
