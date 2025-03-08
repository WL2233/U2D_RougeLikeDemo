using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum EnemyStateType
{ 
    Idle,Patrol,Chase,Attack,Hurt,Death
}

public class Enemy : Character
{
    #region 组件获取
    public SpriteRenderer sr { get; protected set; }
    public Rigidbody2D rb { get; protected set; }
    public Animator anim {  get; protected set; }
    public Collider2D enemyCollider { get; protected set; }
    #endregion
    [Header("目标")]
    [HideInInspector]public Transform player;
    [Header("待机巡逻")]
    public float idleDuration;
    public Transform[] patrolPoints;
    public int targetPointIndex = 0;

    [Header("敌人追击")]
    public float currentSpeed;
    public Vector2 MovementInput { get; set; }
    public float chaseDistance = 3;
    public float attackDistance = 0.8f;
    private Seeker seeker;

    [HideInInspector]public float distance;//判断与玩家的距离 
    [HideInInspector]public List<Vector3> pathPointList = new List<Vector3>();//路径列表
    [HideInInspector]public int currentIndex = 0;//路劲点索引
    private float pathGenerateInterval = 0.5f;//每0.5s生成路径
    private float pathGenerateTimer = 0;//计时器

    [Header("敌人攻击")]
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float meleeAttackDamage;
    [SerializeField] private float attackCoolDownDuration = 2;
    [HideInInspector]public bool isAtttack = true;

    [Header("受伤击退")]
    public bool isHurt;
    public bool canHurt;
    public bool isKnokback = true;
    public float knokBackForce = 10f;
    public float knokBackForceDuration = 0.1f;


    private IState currentState;
    private Dictionary<EnemyStateType, IState> states = new Dictionary<EnemyStateType, IState>();
    private void Awake()
    {
        seeker = GetComponent<Seeker>();
        sr = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        enemyCollider = GetComponent<Collider2D>();

        states.Add(EnemyStateType.Idle, new EnemyIdleState(this));
        states.Add(EnemyStateType.Patrol, new EnemyPatrolState(this));
        states.Add(EnemyStateType.Chase, new EnemyChaseState(this));
        states.Add(EnemyStateType.Attack, new EnemyAttackState(this));
        states.Add(EnemyStateType.Hurt, new EnemyHurtState(this));
        states.Add(EnemyStateType.Death, new EnemyDeathState(this));

        TransitionState(EnemyStateType.Idle);
    }

    public void TransitionState(EnemyStateType type)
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
    //检测得到玩家信息
    public void GetPlayerTransform()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, chaseDistance, playerLayer);
        if (hits.Length > 0)
        {
            player = hits[0].transform;
            distance = Vector2.Distance(player.position, transform.position);
        }
        else
        {
            player = null;
        }
    }
    //敌人受伤事件触发的回调函数
    public void EnemyHurt()
    { 
        isHurt = true;
    }
    #region 移动
    public void Move()
    {
        if (MovementInput.magnitude > 0.1f && currentSpeed >= 0)
        {
            rb.velocity = MovementInput * currentSpeed;

            if (MovementInput.x < 0)
            {
                sr.flipX = false;
            }
            if (MovementInput.x > 0)
            {
                sr.flipX = true;
            }
        }
        else
        {
            rb.velocity = Vector2.zero;
        }
    }
    #endregion

    #region 敌人死亡
    //敌人死亡事件触发的回调函数
    public void EnemyDie()
    { 
        TransitionState(EnemyStateType.Death);
    }
    public void DestroyEnemy()
    {
        Destroy(gameObject);
    }
    #endregion

    #region 攻击冷却协程
    public void StartAttakCooldownCoroutine()
    {
        StartCoroutine(nameof(AttackCooldownCoroutine));
    }
    private IEnumerator AttackCooldownCoroutine()
    {
        yield return new WaitForSeconds(attackCoolDownDuration);
        isAtttack = true;
    }
    #endregion

    #region A*自动寻路
    //自动寻路
    public void AutoPath()
    {
        if (player == null)
            return;

        pathGenerateTimer += Time.deltaTime;

        //间隔一定时间来获取路径点
        if (pathGenerateTimer >= pathGenerateInterval && player != null)
        {
            GeneratePath(player.position);
            pathGenerateTimer = 0;//重置计时器
        }


        //当路径点列表为空时，进行路径计算
        if (pathPointList == null || pathPointList.Count <= 0)
        {
            GeneratePath(player.position);
        }//当敌人到达当前路径点时，递增索引currentIndex并进行路径计算
        else if (currentIndex < pathPointList.Count)
        {
            if (Vector2.Distance(transform.position, pathPointList[currentIndex]) <= 0.1f)
            {
                currentIndex++;
                if (currentIndex >= pathPointList.Count)
                    GeneratePath(player.position);
            }
        }
    }
    //获取路径点
    public void GeneratePath(Vector3 target)
    {
        currentIndex = 0;
        //三个参数：起点、终点、回调函数
        seeker.StartPath(transform.position, target, Path =>
        {
            pathPointList = Path.vectorPath;//Path.vectorPath包含了从起点到终点的完整路径
        });
    }
    #endregion

    //近战攻击动画调用事件
    public void MeleeAttackAnimEvent()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackDistance, playerLayer);
        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponent<Player>() != null)
            {
                hit.GetComponent<Character>().TakeDamage(meleeAttackDamage);
            }
        }
    }
    public void MoveToPlayer()
    {
        Transform player = GameObject.Find("Player").transform;
        Vector2 direction = (player.position - transform.position).normalized;
        rb.velocity = direction * currentSpeed;
        if (rb.velocity.x < 0)
        {
            sr.flipX = true;
        }
        else if (rb.velocity.x < 0)
        {
            sr.flipX = false;
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere (transform.position, attackDistance);
    }
}
