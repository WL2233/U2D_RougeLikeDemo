using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Character : MonoBehaviour
{
    [Header("属性")]
    [SerializeField] private float maxHealth;
    [SerializeField] private float currrentHealth;

    [Header("受伤效果")]
    [SerializeField] private GameObject hitPrefab;

    [Header("无敌")]
    public bool isInvincible;
    [SerializeField] protected float invincibleDuration;

    [Header("UI")]
    public UnityEvent<float, float> OnHealthUpdate;
    public UnityEvent OnHurt;
    public UnityEvent OnDie;

    public float MaxHealth { get => maxHealth; set => maxHealth = value; }
    public float CurrrentHealth { get => currrentHealth; set => currrentHealth = value; }
    protected virtual void OnEnable()
    {
        CurrrentHealth = MaxHealth;
        OnHealthUpdate?.Invoke(MaxHealth, CurrrentHealth);
    }
    public virtual void TakeDamage(float _damage)
    {
        if (isInvincible)
        {
            Debug.Log("处于无敌状态");
            return;
        }

        if (CurrrentHealth - _damage > 0)
        {
            CurrrentHealth -= _damage;
            OnHurt?.Invoke();
        }
        else
        {
            Die();
            OnDie?.Invoke();
        }
        //显示伤害数字
        GameManager.instance.ShowText("-" + _damage, transform.position, Color.red);
        HitFx();
        OnHealthUpdate?.Invoke(MaxHealth, CurrrentHealth);
    }
    public virtual void Die()
    {
        CurrrentHealth = 0;
        Debug.Log("死亡");
    }
    public void RestoreHealth(float _value)
    {

        if (CurrrentHealth + _value >= MaxHealth)
            CurrrentHealth = MaxHealth;
        else
            CurrrentHealth += _value;

        OnHealthUpdate?.Invoke(MaxHealth, CurrrentHealth);
    }
    protected virtual IEnumerator InvincibleCoroutine()
    { 
        isInvincible = true;

        yield return new WaitForSeconds(invincibleDuration);

        isInvincible = false;
    }
    public void HitFx()
    {
        Instantiate(hitPrefab,transform.position,Quaternion.identity);
    }
}
