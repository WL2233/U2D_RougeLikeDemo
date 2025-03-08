using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrolState : IState
{
    Enemy enemy;
    private Vector2 direction;
    private float stopTime = 0;//敌人停止运动的时间
    private float stopThreshold = 2;//停止的阈值
    public EnemyPatrolState(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public void OnEnter()
    {
        GeneratePatrolPoint();
        enemy.anim.Play("Move");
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
        //检测是否受伤
        if (enemy.isHurt && enemy.canHurt)
            enemy.TransitionState(EnemyStateType.Hurt);

        enemy.GetPlayerTransform();
        //是否检测到玩家
        if (enemy.player != null)
        {
            enemy.TransitionState(EnemyStateType.Chase);
        }
        //巡逻列表为空，则重新生成巡逻点
        if (enemy.pathPointList.Count <= 0 || enemy.pathPointList == null)
        {
            GeneratePatrolPoint();
        }
        else 
        {
            //到达路径点时，更新到下一个路径点
            if (Vector2.Distance(enemy.transform.position, enemy.pathPointList[enemy.currentIndex]) <= 0.1f)
            {
                enemy.currentIndex++;
                //到达一个巡逻点，切换为闲置状态
                if (enemy.currentIndex >= enemy.pathPointList.Count)
                {
                    enemy.TransitionState(EnemyStateType.Idle);
                }
                else
                {
                    //未到达巡逻点，继续移动
                    direction = (enemy.pathPointList[enemy.currentIndex] - enemy.transform.position).normalized;
                    enemy.MovementInput = direction;
                }
            }
            else
            {//（还未到达寻路点）相撞处理，敌人不在巡逻网格中

                //敌人刚体的速度小于默认速度，并且还未到达巡逻点
                if (enemy.rb.velocity.magnitude < enemy.currentSpeed && enemy.currentIndex < enemy.pathPointList.Count)
                {
                    if (enemy.rb.velocity.magnitude <= enemy.currentSpeed - 0.1f)//速度小于0.1,寻找在寻路范围外的敌人
                    {
                        if (enemy.rb.velocity.magnitude <= 0.1f)
                        {
                            //在寻路范围之外重新移动至寻路点
                            direction = (enemy.pathPointList[enemy.currentIndex] - enemy.transform.position).normalized;
                            enemy.MovementInput = direction;
                        }

                        stopTime += Time.deltaTime;
                    }
                }
            }

            if (stopTime >= stopThreshold)
            {
                stopTime = 0;
                enemy.TransitionState(EnemyStateType.Idle);
            }
        }
    }

    public void GeneratePatrolPoint()
    { 
        while (true)
        {
            int i = Random.Range(0, enemy.patrolPoints.Length);
            //排除当前索引
            if (enemy.targetPointIndex != i)
            { 
                enemy.targetPointIndex = i;
                break;
            }
        }
        //将巡逻点赋给路径函数
        enemy.GeneratePath(enemy.patrolPoints[enemy.targetPointIndex].position);
    }
}
