using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    //private Rigidbody2D rb;
    //private SpriteRenderer sr;
    //private Animator anim;
    //private BoxCollider2D bd;
    //public Vector2 MovementInput { get; set; }
    //[Header("属性")]
    //[SerializeField] private float curremtSpeed = 0;

    //[Header("攻击")]
    //[SerializeField] private float attackCooldown;



    //private bool isAttack = true;
    //private bool isDie;

    //private bool isHurt;

    //private void Awake()
    //{
    //    rb = GetComponent<Rigidbody2D>();
    //    sr = GetComponentInChildren<SpriteRenderer>();
    //    anim = GetComponentInChildren<Animator>();
    //    bd = GetComponent<BoxCollider2D>();

    //}
    //private void Update()
    //{
    //    SetAnimation();
    //}
    //private void FixedUpdate()
    //{
    //    if (!isDie && !isHurt)
    //        Move();
    //}


    //private IEnumerator AttackCoroutine()
    //{
    //    anim.SetTrigger("Attack");
    //    yield return new WaitForSeconds(attackCooldown);
    //    isAttack = true;
    //}
    //public void Attack()
    //{
    //    if (isAttack)
    //    {
    //        isAttack = false;
    //        StartCoroutine(nameof(AttackCoroutine));
    //    }
    //}
    //public void EnemyHurt()
    //{
    //    isHurt = true;
    //    anim.SetTrigger("Hurt");
    //}
    //public void Knockback(Vector3 pos)
    //{
    //    if (!isKnokback || isDie)
    //        return;

    //    StartCoroutine(KnockbackCoroutine(pos));

    //}
    //private IEnumerator KnockbackCoroutine(Vector3 pos)
    //{
    //    var direction = (transform.position - pos).normalized;;
    //    rb.AddForce(direction * knokBackForce, ForceMode2D.Impulse);//必须要禁止敌人移动，否则刚体会被赋予其它的值

    //    yield return new WaitForSeconds(knokBackForceDuration);
    //    isHurt = false;
    //}
    //public void EnemyDie()
    //{
    //    rb.velocity = Vector2.zero;
    //    isDie = true;
    //    bd.enabled = false;
    //}
    //private void SetAnimation()
    //{
    //    anim.SetBool("IsMove", MovementInput.magnitude > 0);
    //    anim.SetBool("IsDie", isDie);
    //}


}
