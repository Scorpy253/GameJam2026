using UnityEngine;

public class MeteorChild : MonoBehaviour
{
    private float damage;
    private SpellsList.Element elem;
    private Vector2 startPos;
    private Vector2 targetPos;
    private float duration;
    private float elapsed;
    private bool landed;
    private Animator anim;

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }

    public void Init(float dmg, SpellsList.Element element, Vector2 impactPos, float fallDuration)
    {
        damage = dmg;
        elem = element;
        startPos = transform.position;
        targetPos = impactPos;
        duration = Mathf.Max(0.01f, fallDuration);
    }

    void Update()
    {
        if (landed) return;

        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        transform.position = Vector2.Lerp(startPos, targetPos, t);

        if (t >= 1f)
        {
            landed = true;
            DealDamage();
            if (anim != null)
            {
                anim.SetBool("Died", true);
            }
        }
    }

    public void DealDamage()
    {
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 2.2f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            EnemyAI ai = enemies[i].GetComponentInParent<EnemyAI>();
            if (ai != null)
            {
                ai.TakeDamage(damage, elem);
                Vector2 pushDir = ((Vector2)ai.transform.position - (Vector2)transform.position).normalized;
                ai.ApplyKnockback(pushDir, 6f, 0.2f);
            }
        }
    }

    public void DestroyMe()
    {
        Destroy(gameObject);
    }
}