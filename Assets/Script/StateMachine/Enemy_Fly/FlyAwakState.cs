using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyAwakState : IState
{
    EnemyFly enemy;
    float stateTimer = 0f;
    public FlyAwakState(EnemyFly enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        enemy.anim.Play("Awak");
        enemy.isInvincible = true;
    }

    public void OnExit()
    {
        enemy.isInvincible = false;
    }

    public void OnFixedUpdate()
    {
    }

    public void OnUpdate()
    {
        stateTimer += Time.deltaTime;
        enemy.rb.velocity = Vector2.zero;
        if (enemy.isHurt)
            enemy.TransitionState(FlyStateType.Hurt);

        if ( stateTimer > 0.8f)
        {
            if (enemy.distance > enemy.attackDistance)//大于攻击距离则为追击状态
            {
                enemy.TransitionState(FlyStateType.Chase);
            }
            else if (enemy.distance < enemy.attackDistance)//小于为攻击状态
            {
                enemy.TransitionState(FlyStateType.Attack);
            }
        }
        else //玩家不在追击范围内，切换为巡逻状态
        {

        }
    }
}
