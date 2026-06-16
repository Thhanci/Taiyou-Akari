using UnityEngine;

public class Crystal_Skill_Controller : MonoBehaviour
{
    // 写法对比：
    // private Animator anim => GetComponent<Animator>(); 只读属性，每次访问时调用 GetComponent
    // private Animator anim; void Awake(){anim = GetComponent<Animator>();} 字段，赋值一次，之后直接用
    private Animator anim => gameObject.GetComponent<Animator>();
    private CircleCollider2D cd => gameObject.GetComponent<CircleCollider2D>();

    private Player player;
    private float crystalExistTimer;
    private bool canExplode;
    private bool canGrow;
    private float growSpeed = 5;
    private Transform closestTarget;

    // whatIsEnemy 是一个 LayerMask（图层遮罩），用来过滤要检测的物体。
    [SerializeField] private LayerMask whatIsEnemy;

    public void SetupCrystal(float _crystalDuration, bool _canExplode, Transform _closestTarget, Player _player)
    {
        player = _player;
        crystalExistTimer = _crystalDuration;
        canExplode = _canExplode;
        closestTarget = _closestTarget;
    }

    public void ChooseRandomEnemy()
    {
        float radius = 25f;
        // 只检测"Enemy"图层的物体
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius, whatIsEnemy);
        if (colliders.Length > 0)
            closestTarget = colliders[Random.Range(0, colliders.Length)].transform;
    }

    private void Update()
    {
        crystalExistTimer -= Time.deltaTime;
        if (crystalExistTimer < 0)
        {
            FinishCrystal();
            return;
        }

        if (closestTarget != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, closestTarget.position, 7f * Time.deltaTime);

            if (Vector2.Distance(transform.position, closestTarget.position) < 0.3f)
                FinishCrystal();
        }

        if (canGrow)
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(3, 3), growSpeed * Time.deltaTime);
    }

    private void AnimationExplodeEvent()
    {
        // 是 OverlapCircleAll 而不是 OverCircle
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, cd.radius);
        foreach (var hit in colliders)
        {
            if (hit.gameObject.GetComponent<Enemy>() != null)
            {
                // 水晶爆炸伤害
                player.stats.DoMagicalDamage(hit.gameObject.GetComponent<CharacterStats>());
            }
        }
    }

    // 水晶爆炸
    public void FinishCrystal()
    {
        if (canExplode)
        {
            canGrow = true;
            // 水晶爆炸
            anim.SetTrigger("Explode");
        }
        else
            SelfDestroy();
    }

    public void SelfDestroy() => Destroy(gameObject);
}



/*
 
写法	                                                               类型	      执行时机
private Animator anim => GetComponent<Animator>();	                   只读属性	   每次访问时调用 GetComponent
private Animator anim; void Awake(){anim = GetComponent<Animator>();}	 字段	   赋值一次，之后直接用
 */