using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyChaseState : IState
{
    EnemyFly enemy;
    public FlyChaseState(EnemyFly enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        enemy.anim.Play("Move");
        GameManager.instance.player.isFighting = true;
    }

    public void OnExit()
    {
    }
    public void OnUpdate()
    {
        if (enemy.isHurt)
            enemy.TransitionState(FlyStateType.Hurt);

        enemy.GetPlayerTransform();

        if (enemy.player != null)
        {
            if (enemy.distance < enemy.attackDistance)//是否处于攻击范围内
                enemy.TransitionState(FlyStateType.Attack);
        }
    }

    public void OnFixedUpdate()
    {
        enemy.MoveToPlayer();
    }

}
