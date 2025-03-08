using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Íæ¼ÒÏÐÖÃ×´Ì¬
/// </summary>
public class PlayerIdleState : IState
{
    Player player;
    public PlayerIdleState(Player player)
    {
        this.player = player;
    }
    public void OnEnter()
    {
        player.anim.Play("playerIdle");
    }
    public void OnUpdate()
    {
        player.anim.SetFloat("Speed", player.rb.velocity.magnitude);

        //ÊÜÉË
        if (player.isHurt)
        {
            player.TransitionState(PlayerStateType.Hurt);
        }

        if (player.inputDirection != Vector2.zero)
        {
            player.TransitionState(PlayerStateType.Move);
        }
        //·­¹ö
        if (player.isDodging)
        {
            player.TransitionState(PlayerStateType.Dodge);
        }
        //½üÕ½¹¥»÷
        if (player.isMeleeAttack)
        {
            player.TransitionState(PlayerStateType.MeleeAttack);
        }
    }

    public void OnFixedUpdate()
    {
    }
    public void OnExit()
    {
    }


}
