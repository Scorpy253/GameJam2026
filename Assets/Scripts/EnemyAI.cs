using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private GameObject playerRef;
    public static GameObject playerInputForPrefab;
    public string EnemyType;
    public string EnemyElement;
    private BasicEnemy ActiveAI;
    public float spdMulti;
    public float dmgMulti;
    public float hpMulti;
    private Coroutine slowRoutine;
    protected float SpeedMultiplier = 1f;
    private Animator animator;
    private HitFlash hitFlash;

    public bool IsEnraged => ActiveAI != null && ActiveAI.IsEnraged;

    public static Transform GetTargetTransform()
    {
        if (MeteorStrikeCast.ActiveTargetDot != null && MeteorStrikeCast.ActiveTargetDot.gameObject.activeInHierarchy)
            return MeteorStrikeCast.ActiveTargetDot;
        if (SnowManCast.ActiveSnowMan != null && SnowManCast.ActiveSnowMan.gameObject.activeInHierarchy)
            return SnowManCast.ActiveSnowMan;
        return playerInputForPrefab != null ? playerInputForPrefab.transform : null;
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        hitFlash = GetComponent<HitFlash>();

        if (playerRef != null)
            playerInputForPrefab = playerRef;
        else if (playerInputForPrefab == null)
            playerInputForPrefab = GameObject.FindGameObjectWithTag("Player");

        switch (EnemyType)
        {
            case "Basic":
                ActiveAI = new BasicEnemy(this.transform, animator, EnemyElement, spdMulti, dmgMulti, hpMulti);
                break;
            case "Ranged":
                ActiveAI = new RangedEnemy(this.transform, animator, EnemyElement, spdMulti, dmgMulti, hpMulti);
                break;
        }
    }

    void Update()
    {
        if (ActiveAI == null) return;
        ActiveAI.MoveTowardsEnemy();
        ActiveAI.Cooldown += Time.deltaTime;
        if (ActiveAI.HP <= 0)
        {
            ActiveAI.PayPlayer();
            Destroy(gameObject);
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (ActiveAI == null) return;
        if (collision.CompareTag("Player") && EnemyType == "Basic" && ActiveAI.Cooldown >= ActiveAI.CooldownSet)
        {
            PlayerInformation playerInfo = collision.GetComponentInParent<PlayerInformation>();
            if (playerInfo != null)
            {
                playerInfo.TakeDamage(Mathf.RoundToInt(ActiveAI.DMG), transform);
                ActiveAI.Cooldown = 0f;
            }
            else
            {
                Debug.LogWarning("Hit object tagged 'Player', but no PlayerInformation component was found!");
            }
        }
    }

    public void TakeDamage(float totaldamage, SpellsList.Element spellElement)
    {
        if (ActiveAI == null) return;

        SpellsList.Element enemyElem = ParseEnemyElement(EnemyElement);
        SpellsList.Element arenaElem = PlayerInputs.CurrentArenaElement;

        if (enemyElem == spellElement && enemyElem == arenaElem)
            return;

        if (IsOppositeElement(enemyElem, spellElement))
            totaldamage *= 1.5f;

        if (hitFlash != null)
            hitFlash.Flash();

        ActiveAI.TakeDamage(totaldamage);
    }

    private static SpellsList.Element ParseEnemyElement(string elementName)
    {
        if (string.IsNullOrEmpty(elementName)) return SpellsList.Element.Wind;
        if (System.Enum.TryParse(elementName, true, out SpellsList.Element parsed))
            return parsed;
        if (elementName.Equals("Ice", System.StringComparison.OrdinalIgnoreCase))
            return SpellsList.Element.Water;
        return SpellsList.Element.Wind;
    }

    private static bool IsOppositeElement(SpellsList.Element enemyElem, SpellsList.Element spellElem)
    {
        if (enemyElem == SpellsList.Element.Wind || spellElem == SpellsList.Element.Wind)
            return false;

        bool fireAndIce = (enemyElem == SpellsList.Element.Fire && spellElem == SpellsList.Element.Water) ||
                          (enemyElem == SpellsList.Element.Water && spellElem == SpellsList.Element.Fire);

        bool lightningAndEarth = (enemyElem == SpellsList.Element.Lightning && spellElem == SpellsList.Element.Earth) ||
                                 (enemyElem == SpellsList.Element.Earth && spellElem == SpellsList.Element.Lightning);

        return fireAndIce || lightningAndEarth;
    }

    public void ApplyKnockback(Vector2 dir, float force, float duration = 0.2f)
    {
        if (ActiveAI != null)
            ActiveAI.ApplyKnockback(dir, force, duration);
    }

    public void ApplySlow(float multiplier, float duration)
    {
        if (slowRoutine != null) StopCoroutine(slowRoutine);
        slowRoutine = StartCoroutine(SlowCoroutine(multiplier, duration));
    }

    public float GetHealth()
    {
        return ActiveAI != null ? ActiveAI.HP : 0f;
    }

    public float GetDamage()
    {
        return ActiveAI != null ? ActiveAI.DMG : 0f;
    }

    public void Enrage(float hpMult, float dmgMult, float sizeBonus)
    {
        if (ActiveAI == null || ActiveAI.IsEnraged) return;

        ActiveAI.HP *= hpMult;
        ActiveAI.DMG *= dmgMult;
        transform.localScale *= (1f + sizeBonus);
        ActiveAI.IsEnraged = true;
    }

    private IEnumerator SlowCoroutine(float multiplier, float duration)
    {
        if (ActiveAI != null) ActiveAI.speedMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        if (ActiveAI != null) ActiveAI.speedMultiplier = 1f;
        slowRoutine = null;
    }
}

public class BasicEnemy
{
    protected Transform Mylegsbro;
    protected Animator myAnimator;
    protected string MyElement;
    protected float moveSpeed = 1f;
    public float stopDistance = 0f;
    public float Cooldown;
    public float CooldownSet;
    public float HP;
    public float DMG;
    protected Vector3 knockbackDir;
    protected float knockbackSpeed;
    protected float knockbackTimer;
    public float speedMultiplier;
    public bool IsEnraged = false;

    public BasicEnemy(Transform transform, Animator anim, string element, float spdMulti, float dmgMulti, float hpMulti)
    {
        Mylegsbro = transform;
        myAnimator = anim;
        MyElement = element;
        CooldownSet = 1.5f;
        Cooldown = 0;
        HP = 100 * hpMulti;
        DMG = 10 * dmgMulti;
        moveSpeed = 1 * spdMulti;
        speedMultiplier = 1f;
    }

    protected bool HandleKnockback()
    {
        if (knockbackTimer <= 0f) return false;

        knockbackTimer -= Time.deltaTime;
        Mylegsbro.position += knockbackDir * knockbackSpeed * Time.deltaTime;
        knockbackSpeed = Mathf.Lerp(knockbackSpeed, 0f, 10f * Time.deltaTime);
        return true;
    }

    public virtual void MoveTowardsEnemy()
    {
        if (EnemyAI.GetTargetTransform() == null) return;
        if (HandleKnockback()) return;

        Vector3 toTarget = GetDirectionToPlayer();
        if (toTarget.magnitude > stopDistance)
            MoveTowardsPlayer(toTarget);
        else
            UpdateFacingAnim(toTarget, false);
    }

    public void ApplyKnockback(Vector2 dir, float force, float duration = 0.2f)
    {
        knockbackDir = new Vector3(dir.x, dir.y, 0f).normalized;
        knockbackSpeed = force;
        knockbackTimer = duration;
    }

    public Vector3 GetDirectionToPlayer()
    {
        Transform target = EnemyAI.GetTargetTransform();
        if (target == null) return Vector3.zero;

        Vector3 direction = target.position - Mylegsbro.position;
        direction.z = 0f;
        return direction;
    }

    protected void UpdateFacingAnim(Vector3 direction, bool isMoving)
    {
        if (myAnimator == null) return;

        int dir = 0;
        if (direction.sqrMagnitude > 0.01f)
        {
            if (Mathf.Abs(direction.y) >= Mathf.Abs(direction.x))
                dir = direction.y < 0f ? 1 : 2;
            else
                dir = direction.x < 0f ? 3 : 4;
        }

        myAnimator.SetInteger("Direction", isMoving ? dir : 0);
        myAnimator.SetInteger("Idling", dir);
    }

    public bool InRange()
    {
        return GetDirectionToPlayer().magnitude <= stopDistance;
    }

    public void MoveTowardsPlayer()
    {
        MoveTowardsPlayer(GetDirectionToPlayer());
    }

    public void MoveTowardsPlayer(Vector3 toTarget)
    {
        UpdateFacingAnim(toTarget, true);
        Vector3 moveDir = toTarget.normalized;
        Mylegsbro.position += moveDir * (moveSpeed * speedMultiplier) * Time.deltaTime;
    }

    public void TakeDamage(float totaldamage)
    {
        HP -= totaldamage;
    }

    public void PayPlayer()
    {
        if (EnemyAI.playerInputForPrefab == null) return;
        PlayerInformation playerInfo = EnemyAI.playerInputForPrefab.GetComponent<PlayerInformation>();
        if (playerInfo == null) return;
        float minutesElapsed = Time.timeSinceLevelLoad / 60f;
        float intervals = Mathf.Floor(minutesElapsed / 10f);
        int goldReward = 10 + Mathf.RoundToInt(2.5f * intervals * (intervals + 1f));
        playerInfo.totalGold += goldReward;
        int shardReward = IsEnraged ? 3 : 1;
        switch (MyElement)
        {
            case "Fire":
                playerInfo.Firecoin += shardReward;
                break;
            case "Water":
                playerInfo.Watercoin += shardReward;
                break;
            case "Earth":
                playerInfo.Earthcoin += shardReward;
                break;
            case "Wind":
                playerInfo.Windcoin += shardReward;
                break;
            case "Lightning":
                playerInfo.Lightcoin += shardReward;
                break;
        }
        PlayerHUDUI.RefreshCurrency();
    }
}

public class RangedEnemy : BasicEnemy
{
    private static Dictionary<string, GameObject> spellCache = new Dictionary<string, GameObject>();
    GameObject loadedSpell;

    public RangedEnemy(Transform transform, Animator anim, string element, float spdMulti, float dmgMulti, float hpMulti) : base(transform, anim, element, spdMulti, dmgMulti, hpMulti)
    {
        stopDistance = 5.5f;
        loadedSpell = LoadSpellByElement(element);
        CooldownSet = 3f;
    }

    private GameObject LoadSpellByElement(string element)
    {
        if (spellCache.TryGetValue(element, out GameObject cachedSpell))
            return cachedSpell;
        GameObject loadedSpell = Resources.Load<GameObject>($"SpellPrefabs/BulletPlaceholder");
        if (loadedSpell == null)
            Debug.LogWarning($"Spell prefab not found at Resources/SpellPrefabs/BulletPlaceholder");
        else
            spellCache[element] = loadedSpell;
        return loadedSpell;
    }

    public override void MoveTowardsEnemy()
    {
        if (EnemyAI.GetTargetTransform() == null) return;
        if (HandleKnockback()) return;

        Vector3 toTarget = GetDirectionToPlayer();
        if (toTarget.magnitude > stopDistance)
        {
            MoveTowardsPlayer(toTarget);
        }
        else
        {
            UpdateFacingAnim(toTarget, false);
            ShootPlayer(toTarget);
        }
    }

    public void ShootPlayer(Vector3 toTarget)
    {
        if (Cooldown >= CooldownSet && loadedSpell != null)
        {
            GameObject obj = Object.Instantiate(loadedSpell, Mylegsbro.position, Quaternion.identity);
            MoveProjectile proj = obj.GetComponent<MoveProjectile>();
            if (proj != null)
            {
                proj.TargetDirection = toTarget.normalized;
                proj.damage = Mathf.RoundToInt(DMG * 0.5f);
            }
            Cooldown = 0f;
        }
    }
}