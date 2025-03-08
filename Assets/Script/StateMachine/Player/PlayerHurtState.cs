using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ÕÊº“ ‹…À◊¥Ã¨
/// </summary>
public class PlayerHurtState : IState
{
    Player player;
    private AnimatorStateInfo info;
    public PlayerHurtState(Player player)
    {
        this.player = player;
    }

    public void OnEnter()
    {
        player.anim.SetTrigger("Hurt");
    }
    public void OnUpdate()
    {
        info = player.anim.GetCurrentAnimatorStateInfo(0);
        if (info.normalizedTime >= 0.95f)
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
        player.isHurt = false;
    }


}
