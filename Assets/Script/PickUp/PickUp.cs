using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PickUp : MonoBehaviour
{
    public enum PickUpType
    {
        Coin, HealingPotion
    }
    [Header("道具类型")]
    [SerializeField] private PickUpType pickUpType;
    [SerializeField] private int value;
    [Header("金币动画")]
    [SerializeField] private float throwHeight = 1;
    [SerializeField] private float throwDuration = 1;
    [Header("拾取范围")]
    [SerializeField] private float pickUpDistance = 3;
    [SerializeField] private float moveSpeed = 5;
    private bool canPickUp = false;

    private Player player;
    private Rigidbody2D rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = FindAnyObjectByType<Player>();
    }
    private void Start()
    {
    }
    private void Update()
    {
        //移动到玩家
        if (canPickUp && Vector2.Distance(transform.position, player.transform.position) <= pickUpDistance)
        {
            Vector2 dir = (player.transform.position - transform.position).normalized;
            transform.Translate(dir * moveSpeed * Time.deltaTime);

            if (Vector2.Distance(transform.position, player.transform.position) <= 0.1f)
                CollectPickUp();
        }
    }
    //动画函数
    private void ThrowItm()
    {
        //使用DoTween设置跳跃动画
        transform.DOJump(transform.position, throwHeight, 1, throwDuration)
        .OnComplete(() =>
        {
            canPickUp = true;
        });

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (canPickUp && collision.GetComponent<Player>() != null)
        {
            CollectPickUp();
        }
    }
    //根据道具类型来执行相应的逻辑
    private void CollectPickUp()
    {
        switch (pickUpType)
        {
            case PickUpType.Coin:
                //拾取金币
                HandleCoinPickUp();
                break;
            case PickUpType.HealingPotion:
                //拾取治疗药水
                HandleHealingPotionPickUp();

                break;
        }

        Destroy(gameObject);
    }
    //拾取金币逻辑
    private void HandleCoinPickUp()
    {
        GameManager.instance.AddCions(value);
        GameManager.instance.ShowText("+" + value, transform.position, Color.yellow);

    }
    //拾取治疗药水逻辑
    private void HandleHealingPotionPickUp()
    {
        player.RestoreHealth(value);
        GameManager.instance.ShowText("+" + value, transform.position, Color.green);
    }
    #region 设置物品初始速度
    public void RandomVelocity()
    {
        StartCoroutine(nameof(RandomVelocityCorourine));
    }

    IEnumerator RandomVelocityCorourine()
    {
        Vector2 randomVelocity = new Vector2(Random.Range(-8f, 8f), Random.Range(-8f, 8f));
        rb.velocity = randomVelocity;
        yield return new WaitForSeconds(0.1f);
        rb.velocity = Vector2.zero;
        ThrowItm();
    }
    #endregion

}
