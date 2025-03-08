using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 玩家闪避状态
/// </summary>
public class PlayerDodgeState : IState
{
    Player player;
    private float dodgeTimer = 0;
    public PlayerDodgeState(Player player)
    {
        this.player = player;
    }

    public void OnEnter()
    {

    }
    public void OnUpdate()
    {
        //受伤
        if (player.isHurt)
        {
            player.TransitionState(PlayerStateType.Hurt);
        }

        player.anim.SetBool("IsDodge", player.isDodging);
        if (player.isDodging == false)
        {
            player.TransitionState(PlayerStateType.Idle);
        }
    }
    public void OnFixedUpdate()
    {
        Dodge();
    }

    public void OnExit()
    {
    }

    private void Dodge()
    {
        if (!player.isDodgeOnCooldown)
        {
            if (dodgeTimer <= player.dodgeDuration)
            {
                //mode为瞬间施力
                player.rb.AddForce(player.inputDirection * player.dodgeForce, ForceMode2D.Impulse);
                dodgeTimer += Time.fixedDeltaTime;
            }
            else
            {
                player.isDodging = false;
                player.isDodgeOnCooldown = true;
                Debug.Log("翻滚开始冷却");
                player.DodgeOnCooldown();//调用翻滚冷却协程
                dodgeTimer = 0;
            }
        }
    }
}
