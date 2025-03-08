using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyIdleState : IState
{
    EnemyFly enemy;
    public FlyIdleState(EnemyFly enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        enemy.anim.Play("Idle");
        enemy.rb.velocity = Vector2.zero;
        enemy.isInvincible = true;
    }

    public void OnExit()
    {
        enemy.isInvincible = false;
    }
    public void OnUpdate()
    {
       if (enemy.isHurt)
            enemy.TransitionState(FlyStateType.Hurt);

        enemy.GetPlayerTransform();//获取玩家信息

        if (enemy.player != null)
            enemy.TransitionState(FlyStateType.Awak);
    }

    public void OnFixedUpdate()
    {
    }

}
