using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyAttackState : IState
{
    EnemyFly enemy;
    private AnimatorStateInfo info;
    public FlyAttackState(EnemyFly enemy)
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
    public void OnUpdate()
    {
        if (enemy.isHurt)
            enemy.TransitionState(FlyStateType.Hurt);

        enemy.rb.velocity = Vector3.zero;

        float x = enemy.player.position.x - enemy.transform.position.x;
        if (x > 0)
        {
            enemy.sr.flipX = false;
        }
        else
        {
            enemy.sr.flipX = true;
        }
        //获取敌人当前播放的动画状态的信息
        info = enemy.anim.GetCurrentAnimatorStateInfo(0);

        if (info.normalizedTime >= 1)//动画播放完毕
        {
            enemy.TransitionState(FlyStateType.Chase);
        }
    }

    public void OnFixedUpdate()
    {

    }

}
