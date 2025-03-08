using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 玩家近战攻击状态
/// </summary>
public class PlayerMeleeAttackState : IState
{
    Player player;
    public PlayerMeleeAttackState(Player player)
    {
        this.player = player;
    }

    public void OnEnter()
    {
        player.anim.speed = player.attackAnimSpeed;
        player.anim.SetBool("IsAttack", player.isMeleeAttack);
    }

    public void OnUpdate()
    {
        //受伤
        if (player.isHurt)
        {
            player.TransitionState(PlayerStateType.Hurt);
        }

        if (player.isMeleeAttack == false)
        {
            player.TransitionState(PlayerStateType.Idle);
        }
    }
    public void OnFixedUpdate()
    {
        player.Move();
    }
    public void OnExit()
    {
        player.anim.speed = 1;
    }


}
