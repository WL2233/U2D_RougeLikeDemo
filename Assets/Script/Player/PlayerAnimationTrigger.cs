using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationTrigger : MonoBehaviour
{   
    Player player => GetComponentInParent<Player>();

    private void MeleeAttackTrigger(float _isAttack)
    {
        player.MeleeAttackAinmEvent(_isAttack);
    }

    private void CreateArrow()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(player.transform.position, player.arrowRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponent<Enemy>() != null)
            { 
                player.createArrowToEnemy();
                return;
            }
        }
        player.CreateArrow();
    }

}
