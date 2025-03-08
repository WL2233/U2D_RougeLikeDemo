using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
public enum PlayerStateType
{ 
    Idle,Move,Dodge,MeleeAttack,Hurt,Death
}
public enum WeaponType
{ 
    Sword,Arrow
}
public class Player : Character
{
    [Header("武器类型")]
    public WeaponType weaponType;
    public bool isFighting;
    [Header("获取玩家输入")]
    public PlayerInput input;
    [Header("移动")]
    public Vector2 inputDirection;
    public float normalSpeed = 5;//默认速度
    public float attackSpeed = 1;//攻击速度
    public float currentSpeed;//当前移动速度
    private Vector2 lasetMoveDirection;
    [Header("近战攻击")]
    public bool isMeleeAttack;
    public float attackAnimSpeed = 1;//攻击动画的速度
    public float meleeAttackDamage;//近战攻击伤害
    public Vector2 attackSize = new Vector2(1f,1.8f);//攻击范围的尺寸
    public float offsetX = 1;//X轴偏移量
    public float offsetY = 0.5f;//Y轴偏移量
    public LayerMask enemyLayer;//获取敌人图层
    public LayerMask destructibleLayer;//获取可破坏物体图层
    private Vector2 attackAreaPos;

    [Header("远程攻击")]
    public GameObject arrowPrefab;
    public int arrowDamage = 5;//远程攻击伤害
    public float arrowCooldown = 0.6f;//远程攻击冷却
    public float arrowRadius = 4;//远程攻击范围
    private bool canArrow = true;

    [Header("玩家闪避")]
    public bool isDodging = false;
    public float dodgeForce;//闪避的推力
    public float dodgeDuration = 0;
    public float dodgeCooldown = 2;//闪避冷却时间
    public bool isDodgeOnCooldown = false;//闪避是否处于冷却中
    public UnityEvent<float> OnDodgeUpdate;
    [Header("受伤死亡")]
    public bool isHurt;
    public bool isDead;
    public SpriteRenderer sr { get; private set;}
    public Rigidbody2D rb {get; private set;}
    public Animator anim {get; private set;}
    private Transform srTransform;

    private IState currentState;//当前状态
    private Dictionary<PlayerStateType, IState> states = new Dictionary<PlayerStateType, IState>();
    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        srTransform = transform.GetChild(0).GetComponent<Transform>();

        input.EnableGamePlayInput();

        states.Add(PlayerStateType.Idle, new PlayerIdleState(this));
        states.Add(PlayerStateType.Move, new PlayerMoveState(this));
        states.Add(PlayerStateType.Dodge, new PlayerDodgeState(this));
        states.Add(PlayerStateType.MeleeAttack, new PlayerMeleeAttackState(this));
        states.Add(PlayerStateType.Hurt, new PlayerHurtState(this));
        states.Add(PlayerStateType.Death, new PlayerDeathState(this));

        TransitionState(PlayerStateType.Idle);

    }
    private void Start()
    {
        OnHealthUpdate?.Invoke(MaxHealth, CurrrentHealth);
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        input.onMove += Move;
        input.onDodge += Dodge;
        input.onMeleeAttack += MeleeAttack;
        input.onStopMove += StopMove;
        input.onCollect += Collect;
        input.onFunction += Function;
    }
    private void OnDisable()
    {
        input.onMove -= Move;
        input.onDodge -= Dodge;
        input.onMeleeAttack -= MeleeAttack;
        input.onStopMove -= StopMove;
        input.onCollect -= Collect;
        input.onFunction -= Function;
    }
    public void TransitionState(PlayerStateType type)
    {
        if (currentState != null)
        {
            currentState.OnExit();
        }
        currentState = states[type];
        currentState.OnEnter();
    }

    private void Update()
    {
        currentState.OnUpdate();

    }
    private void FixedUpdate()
    {
        currentState.OnFixedUpdate();
    }
    #region 功能
    public void Function()
    {
        GameManager.instance.ChangeWeaponType();
    }
    #endregion
    #region 收集
    public void Collect()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 1.5f);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Collect"))
            {
                if (isFighting)
                {
                    GameManager.instance.ShowText("正处于战斗中！无法打开！", transform.position, Color.red);
                    return;
                }

                hit.GetComponent<Collect>().open = true;
            }
        }
    }
    #endregion
    #region 移动
    public void Move(Vector2 moveInput)
    {
        //事件的函数会获取玩家的输入传入到moveInput中
        inputDirection = moveInput;
        lasetMoveDirection = inputDirection;
    }
    public void Move()
    {
        //设置速度
        currentSpeed = isMeleeAttack ? attackSpeed : normalSpeed;

        rb.velocity = inputDirection * currentSpeed;
        if (inputDirection.x < 0)
        { 
            sr.flipX = true;
            //srTransform.localScale = new Vector3(-1, 1, 1);
        }
        if (inputDirection.x > 0)
        { 
            sr.flipX = false;
            //srTransform.localScale = new Vector3(1, 1, 1);
        }
    }

    public void StopMove()
    {
        inputDirection = Vector2.zero;
    }
    #endregion
    #region 翻滚
    public void Dodge()
    {
        if (!isDodgeOnCooldown && !isDodging)
        { 
            isDodging = true;
        }
    }
    //翻滚冷却
    public void DodgeOnCooldown()
    {
        OnDodgeUpdate?.Invoke(dodgeCooldown);//更新闪避冷却条
        StartCoroutine(nameof(DodgeOnCooldownCoroutine));
    }
    private IEnumerator DodgeOnCooldownCoroutine()
    {
        yield return new WaitForSeconds(dodgeCooldown);
        isDodgeOnCooldown = false;
        Debug.Log("翻滚冷却结束");
    }
    #endregion
    #region 近战攻击
    public void MeleeAttack()
    {
        if (isDodging)
            return;

        if (weaponType == WeaponType.Sword)
        {
            isMeleeAttack = true;
            anim.SetTrigger("Attack");
        }
        if (weaponType == WeaponType.Arrow && canArrow)
        {
            isMeleeAttack = true;
            StartCoroutine(nameof(ArrowCoolDownCoroutine));
            anim.SetTrigger("Arrow");
        }
    }
    IEnumerator ArrowCoolDownCoroutine()
    {
        canArrow = false;
        yield return new WaitForSeconds(arrowCooldown);
        canArrow = true;
    }
    public void CreateArrow()
    {
        Vector2 _direction = lasetMoveDirection.normalized;
        //旋转角度
        float dirx = _direction.x;
        float diry = _direction.y;
        var zAngle = Vector3.Angle(Vector3.right, new Vector3(dirx, diry, 0));
        if (diry < 0)
        {
            zAngle = -zAngle;
        }
        GameObject _newArrow = Instantiate(arrowPrefab, transform.position, quaternion.identity);

        _newArrow.GetComponent<ArrowController>().SetUpArrow(_direction);
        _newArrow.transform.rotation = Quaternion.Euler(0, 0, zAngle);
    }
    public void createArrowToEnemy()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, arrowRadius);
        Vector2 _direction = Vector2.zero;
        float zAngle = 0;
        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                 _direction = (hit.transform.position - transform.position).normalized;
                float dirx = _direction.x;
                float diry = _direction.y;
                zAngle = Vector3.Angle(Vector3.right, new Vector3(dirx, diry, 0));
                if (diry < 0)
                {
                    zAngle = -zAngle;
                }
            }
        }
        GameObject _newArrow = Instantiate(arrowPrefab, transform.position, quaternion.identity);
        _newArrow.GetComponent<ArrowController>().SetUpArrow(_direction);
        _newArrow.transform.rotation = Quaternion.Euler(0, 0, zAngle);
    }
    #endregion
    #region 受伤
    public override void TakeDamage(float _damage)
    {
        base.TakeDamage(_damage);
    }
    public void PlayerHurt()
    { 
        isHurt = true;
    }
    #endregion
    #region 死亡
    public void PlayerDead()
    {
        isDead = true;
        input.DisableAllInputs();
        TransitionState(PlayerStateType.Death);
    }
    #endregion
    //攻击动画调用的事件
    public void MeleeAttackAinmEvent(float isAttack)
    {
        attackAreaPos = transform.position;
        offsetX = sr.flipX? -Mathf.Abs(offsetX) : Mathf.Abs(offsetX);

        attackAreaPos.x += offsetX;
        attackAreaPos.y += offsetY;

        Collider2D[] enemyHits = Physics2D.OverlapBoxAll(attackAreaPos, attackSize, 0, enemyLayer);
        Collider2D[] destructibleHits = Physics2D.OverlapBoxAll(attackAreaPos, attackSize, 0, destructibleLayer);

        foreach (Collider2D hit in enemyHits)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                hit.GetComponent<Character>().TakeDamage(meleeAttackDamage * isAttack);
            }
        }

        foreach (Collider2D hit in destructibleHits)
        {
            if (hit.GetComponent<Destructible>() != null)
            {
                hit.GetComponent<Destructible>().DestroyObject();
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(attackAreaPos, attackSize);
        if (weaponType == WeaponType.Arrow)
            Gizmos.DrawWireSphere(transform.position, arrowRadius);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 1.5f);
    }
}
