using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ÕÊº““∆∂Ø◊¥Ã¨
/// </summary>
public class PlayerMoveState : IState
{
    Player player;
    public PlayerMoveState(Player player)
    {
        this.player = player;
    }

    public void OnEnter()
    {
        
    }
    public void OnUpdate()
    {
        player.anim.SetFloat("Speed", player.rb.velocity.magnitude);
        // ‹…À
        if (player.isHurt)
        {
            player.TransitionState(PlayerStateType.Hurt);
        }

        if (player.rb.velocity.magnitude < 0.01f)
        {
            player.TransitionState(PlayerStateType.Idle);
        }
        //∑≠πˆ
        if (player.isDodging)
        {
            player.TransitionState(PlayerStateType.Dodge);
        }
        //Ω¸’Ωπ•ª˜
        if (player.isMeleeAttack)
        {
            player.TransitionState(PlayerStateType.MeleeAttack);
        }
    }
    public void OnFixedUpdate()
    {
        player.Move();
    }

    public void OnExit()
    {
    }


}
