using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 敌人追击状态
/// </summary>
public class EnemyChaseState : IState
{
    Enemy enemy;

    public EnemyChaseState(Enemy enemy)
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

    public void OnFixedUpdate()
    {
        enemy.Move();
    }

    public void OnUpdate()
    {
        if (enemy.isHurt && enemy.canHurt)
            enemy.TransitionState(EnemyStateType.Hurt);

        enemy.GetPlayerTransform();
        enemy.AutoPath();

        if (enemy.player != null)
        {
            //判断自动寻路的路径列表是否为空
            if (enemy.pathPointList.Count == 0 || enemy.pathPointList == null)
                return;

            if (enemy.distance < enemy.attackDistance)//是否处于攻击范围内
                enemy.TransitionState(EnemyStateType.Attack);
            else
            {
                //追击玩家
                Vector2 direction = (enemy.pathPointList[enemy.currentIndex] - enemy.transform.position).normalized;
                enemy.MovementInput = direction;
            }
        }
        else
        {
            //玩家位于追击范围外
            enemy.TransitionState(EnemyStateType.Idle);
        }
    }


}
