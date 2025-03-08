using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 敌人闲置状态
/// </summary>
public class EnemyIdleState : IState
{
    Enemy enemy;
    private float Timer;
    public EnemyIdleState(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        enemy.anim.Play("Idle");
        enemy.rb.velocity = Vector2.zero;
    }

    public void OnExit()
    {

    }

    public void OnFixedUpdate()
    {

    }

    public void OnUpdate()
    {
        if (enemy.isHurt && enemy.canHurt)
            enemy.TransitionState(EnemyStateType.Hurt);

        enemy.GetPlayerTransform();//获取玩家信息

        if (enemy.player != null)
        {
            if (enemy.distance > enemy.attackDistance)//大于攻击距离则为追击状态
            {
                enemy.TransitionState(EnemyStateType.Chase);
            }
            else if (enemy.distance < enemy.attackDistance)//小于为攻击状态
            {
                enemy.TransitionState(EnemyStateType.Attack);
            }
        }
        else //玩家不在追击范围内，切换为巡逻状态
        {
            if (Timer < enemy.idleDuration)
            {
                Timer += Time.deltaTime;
            }
            else
            {
                Timer = 0;
                enemy.TransitionState(EnemyStateType.Patrol);
            }
        }
    }
}
