using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyDieState : IState
{
    EnemyFly enemy;
    public FlyDieState(EnemyFly enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        enemy.anim.Play("Die");
        enemy.rb.velocity = Vector3.zero;
        enemy.enemyCollider.enabled = false;
        GameManager.instance.player.isFighting = false;
    }

    public void OnExit()
    {
    }

    public void OnFixedUpdate()
    {
    }

    public void OnUpdate()
    {
    }
}
