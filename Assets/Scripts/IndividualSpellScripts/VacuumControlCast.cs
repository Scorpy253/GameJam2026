using UnityEngine;
public class VacuumControlCast : MonoBehaviour, SpellInterface
{
    private float damage;
    private float duration = 3.5f;
    private float tickTimer;
    private bool isDying = false;
    private Animator anim;
    private SpellsList.Element elem;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        anim = GetComponent<Animator>();
        transform.rotation = Quaternion.identity;
        elem = element;
        Transform nearest = SpellHelper.FindNearestEnemy(caster.position, 12f, LayerMask.GetMask("Enemies"));
        if (nearest != null)
        {
            Vector2 awayFromCaster = ((Vector2)nearest.position - (Vector2)caster.position).normalized;
            transform.position = (Vector2)nearest.position + awayFromCaster * 1.5f;
        }
    }
    void Update()
    {
        if (isDying) return;
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 4f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            enemies[i].position = Vector2.MoveTowards(enemies[i].position, transform.position, 6f * Time.deltaTime);
        }
        tickTimer += Time.deltaTime;
        if (tickTimer >= 0.4f)
        {
            tickTimer = 0f;
            for (int i = 0; i < enemies.Length; i++)
            {
                if (enemies[i].TryGetComponent(out EnemyAI ai))
                {
                    ai.TakeDamage(damage * 0.15f, elem);
                }
            }
        }
        duration -= Time.deltaTime;
        if (duration <= 0f)
        {
            isDying = true;
            DealDamage();
            if (anim != null) anim.SetBool("Died", true);
            else DestroyMe();
        }
    }
    public void DealDamage()
    {
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 3f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i].TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(damage * 0.6f, elem);
                Vector2 pushDir = ((Vector2)enemies[i].position - (Vector2)transform.position).normalized;
                ai.ApplyKnockback(pushDir, 8f, 0.2f);
            }
        }
    }
    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}