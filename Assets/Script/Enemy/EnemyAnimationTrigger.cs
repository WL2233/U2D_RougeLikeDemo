using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimationTrigger : MonoBehaviour
{
    private Enemy enemy => GetComponentInParent<Enemy>();
    private void DestroyEnemy()
    {
        enemy.DestroyEnemy();
    }

    private void MeleeAttackAnimEvent()
    {
        enemy.MeleeAttackAnimEvent();
    }
}
