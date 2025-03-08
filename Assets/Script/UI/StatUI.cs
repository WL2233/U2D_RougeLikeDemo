using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum StatType 
{
    MaxHealth,MeleeAttackDamage,ArrowDamage,AttackSpeed,MoveSpeed,ArrowAttackRadius
}
public class StatUI : MonoBehaviour
{
    public StatType statType;
    public Player player;

    private void OnValidate()
    {
        UpdateStatUI();
        gameObject.name = statType.ToString();
    }
    private void OnEnable()
    {
        UpdateStatUI();
        UIManager.instance.UpdateWeaponTypeText();
    }
    private void UpdateStatUI()
    {
        Text statUI = GetComponent<Text>();
        if(statType == StatType.MaxHealth)
            statUI.text = "最大生命值：" + player.MaxHealth.ToString();
        if(statType == StatType.MeleeAttackDamage)
            statUI.text = "近战伤害：" + player.meleeAttackDamage.ToString();
        if (statType == StatType.ArrowDamage)
            statUI.text = "远程伤害：" + player.arrowDamage.ToString();
        if(statType == StatType.AttackSpeed)
            statUI.text = "攻速：" + player.attackAnimSpeed.ToString();
        if(statType == StatType.MoveSpeed)
            statUI.text = "移速：" + player.normalSpeed.ToString();
        if(statType == StatType.ArrowAttackRadius)
            statUI.text = "远程攻击范围：" + player.arrowRadius.ToString();
    }
}
