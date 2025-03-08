using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 敌人攻击状态
/// </summary>
public class EnemyAttackState : IState
{
    Enemy enemy;
    private AnimatorStateInfo info;
    public EnemyAttackState(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        if (enemy.isAtttack)
        { 
            enemy.anim.Play("Attack");
            enemy.isAtttack = false;
            enemy.StartAttakCooldownCoroutine();
        }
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

        enemy.rb.velocity = Vector3.zero;

        float x = enemy.player.position.x - enemy.transform.position.x;
        if(x > 0)
        {
            enemy.sr.flipX = true;
        }
        else
        {
            enemy.sr.flipX = false;
        }

        //获取敌人当前播放的动画状态的信息
        info = enemy.anim.GetCurrentAnimatorStateInfo(0);

        if (info.normalizedTime >= 1)//动画播放完毕
        {
            enemy.TransitionState(EnemyStateType.Idle);
        }
    }
}
