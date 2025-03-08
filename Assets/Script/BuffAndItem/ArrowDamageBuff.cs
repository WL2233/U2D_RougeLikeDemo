using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Arrow Damage", menuName = "Buff/Arrow Damage")]
public class ArrowDamageBuff : Buff
{
    public override void Apply()
    {
        base.Apply();
        GameManager.instance.player.arrowDamage += amout;
    }
}
