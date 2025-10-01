using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{


    public static GameManager Ins { get; private set; }
    public event EventHandler OnStateChanged;
    enum State { 
        WaitingToStart,
        CountDownStart,
        GamePlaying,
        GameOver
    }
    float gamePlayingTimerMax = 120;
    float gamePlayingTimer;
    float waitingToStartTimer = 1f;
    float countDownTimer = 3f;

    State state;
    private void Awake()
    {
        if(Ins == null)
        {
            Ins = this;
        }
        else
        {
            Destroy(gameObject);
        }
        state = State.WaitingToStart;
    }

    private void Update()
    {
        switch (state)
        {
            case State.WaitingToStart:
                waitingToStartTimer -= Time.deltaTime;
                if (waitingToStartTimer < 0f)
                {
                    state = State.CountDownStart;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                    waitingToStartTimer = 1f;
                }
                break;
            case State.CountDownStart:
                countDownTimer -= Time.deltaTime;
                if (countDownTimer < 0f)
                {
                    state = State.GamePlaying;
                    gamePlayingTimer = gamePlayingTimerMax; // Reset or set to desired value
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                    countDownTimer = 1f;
                }
                break;
            case State.GamePlaying:
                gamePlayingTimer -= Time.deltaTime;
                if( gamePlayingTimer < 0f)
                {
                    state = State.GameOver;
                    OnStateChanged?.Invoke(this, EventArgs.Empty);
                    gamePlayingTimer = 120f; // Reset or set to desired value
                }
                break;
            case State.GameOver:
                // Handle game over logic
                break;
        }
    }

    public bool isGamePlaying()
    {
        return state == State.GamePlaying;
    }
    public bool isCountDownToStartActive()
    {
        return state == State.CountDownStart;
    }

    public float GetCountDownTimer()
    {
        return countDownTimer;
    }

    public bool IsGameOver()
    {
        return state == State.GameOver;
    }
    public float GetPlayingTimerNormalized()
    {
        return gamePlayingTimer / gamePlayingTimerMax;
    }
}
