using UnityEngine;

public class Clone_Skill_Controller : MonoBehaviour
{
    private Player player;
    private SpriteRenderer sr;
    private Animator anim;
    [SerializeField] private float colorLoosingSpeed;
    private float cloneTimer;
    [SerializeField] private Transform attackHitbox;
    [SerializeField] private float attackHitboxRadius = .8f;
    private Transform closestEnemy;
    private int currentFacingDir = 1;
    // 分身砍到怪就继续生成分身
    private bool canDuplicateClone;
    private float chanceToDuplicate;

    private void Awake()
    {
        sr = gameObject.GetComponent<SpriteRenderer>();
        anim = gameObject.GetComponent<Animator>();
    }

    private void Update()
    {
        cloneTimer -= Time.deltaTime;
        if (cloneTimer < 0)
        {
            // 在Update，逐帧减少
            sr.color = new Color(1, 1, 1, sr.color.a - (Time.deltaTime * colorLoosingSpeed));
            if (sr.color.a <= 0)
                Destroy(gameObject);
        }
    }

    public void SetupClone(Transform _newTransform, float _cloneDuration, bool _canAttack, Vector3 _offset, Transform _closestEnemy, bool _canDuplicate, float _chanceToDuplicate, Player _player)
    {
        if (_canAttack)
            anim.SetInteger("AttackNumber", Random.Range(1, 3));
        player = _player;
        transform.position = _newTransform.position + _offset;
        cloneTimer = _cloneDuration;
        canDuplicateClone = _canDuplicate;
        chanceToDuplicate = _chanceToDuplicate;
        closestEnemy = _closestEnemy;
        FaceClosestTarget();
    }

    private void AnimationTrigger()
    {
        cloneTimer = -.1f;
    }

    private void AttackTrigger()
    {
        // 是OverlapCircleAll而不是OverCircle
        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackHitbox.position, attackHitboxRadius);
        foreach (var hit in colliders)
        {
            Enemy victim = hit.gameObject.GetComponent<Enemy>();
            if (victim == null)
                continue;
            player.stats.DoDamage(hit.gameObject.GetComponent<CharacterStats>());
            player.AddMagicAttack(hit.gameObject.GetComponent<CharacterStats>(), player.addMagicAttackChance);
            if (canDuplicateClone)
            {
                // 反击后，chanceToDuplicate)%的概率触发格挡再次反击
                // Random.Range(0, 100)随机生成一个 0 到 99 之间的整数。
                if (Random.Range(0, 100) < chanceToDuplicate)
                {
                    SkillMananger.instance.clone.CreateClone(hit.transform, new Vector3(.5f * currentFacingDir, 0));
                }
            }
        }
    }

    private void FaceClosestTarget()
    {
        if (closestEnemy != null)
        {
            if (transform.position.x > closestEnemy.position.x)
            {
                currentFacingDir = -1;
                transform.Rotate(0, 180, 0);
            }
        }
    }
}
