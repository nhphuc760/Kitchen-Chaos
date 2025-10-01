using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayingClockUI : MonoBehaviour
{
    [SerializeField] Image timerClock;
    private void Update()
    {
        timerClock.fillAmount = GameManager.Ins.GetPlayingTimerNormalized();
    }
}
