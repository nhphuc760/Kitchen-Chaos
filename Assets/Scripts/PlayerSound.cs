using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    Player player;
    float footstepTimer;
    float footstepTimerMax = 0.5f;
    private void Awake()
    {
        player = GetComponent<Player>();
    }


    private void Update()
    {
        footstepTimer -= Time.deltaTime;
        if (footstepTimer < 0)
        {
            footstepTimer = footstepTimerMax;
            
            if (player.IsWalking())
            {
                SoundManager.Ins.PlayFootStepSound(player.transform.position);
            }
        }
    }

}
