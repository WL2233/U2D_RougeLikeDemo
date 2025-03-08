using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 敌人受伤状态
/// </summary>
public class EnemyHurtState : IState
{
    Enemy enemy;
    private Vector2 direction;
    private float timer;
    public EnemyHurtState(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        enemy.anim.Play("Hurt");
    }

    public void OnExit()
    {
        enemy.isHurt = false;
    }

    public void OnFixedUpdate()
    {
        if (timer <= enemy.knokBackForceDuration)
        {
            enemy.rb.AddForce(direction * enemy.knokBackForce, ForceMode2D.Impulse);
            timer += Time.deltaTime;
        }
        else
        {
            timer = 0;
            enemy.TransitionState(EnemyStateType.Idle);
        }
    }

    public void OnUpdate()
    {
        if(enemy.isKnokback)
        {
            if (enemy.player != null)
            {
                direction = (enemy.transform.position - enemy.player.position).normalized;
            }
            else
            {
                //敌人在追击范围之外受到攻击
                Transform player = GameObject.FindWithTag("Player").transform;
                direction = (enemy.transform.position - player.position);
                
            }
        }
    }
}
