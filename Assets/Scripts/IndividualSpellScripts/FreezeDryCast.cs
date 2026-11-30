using UnityEngine;

public class FreezeDryCast : MonoBehaviour, SpellInterface
{
    private float tickDamage;
    private float duration = 5f;
    private float tickTimer;
    private Animator anim;
    private SpellsList.Element elem;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        tickDamage = finalDamage * 0.5f;
        anim = GetComponent<Animator>();
        transform.rotation = Quaternion.identity;
        elem = element;
        Transform nearest = SpellHelper.FindNearestEnemy(caster.position, 12f, LayerMask.GetMask("Enemies"));
        if (nearest != null)
        {
            transform.position = nearest.position;
        }
    }

    void Update()
    {
        tickTimer += Time.deltaTime;
        if (tickTimer >= 0.45f)
        {
            tickTimer = 0f;
            Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 2.6f, LayerMask.GetMask("Enemies"));
            for (int i = 0; i < enemies.Length; i++)
            {
                if (enemies[i].TryGetComponent(out EnemyAI ai))
                {
                    ai.TakeDamage(tickDamage, elem);
                    // TODO: Plug in your EnemyAI attack-debuff method here (e.g. ai.ApplyAttackDebuff(0.3f, 0.6f);)
                }
            }
        }

        duration -= Time.deltaTime;
        if (duration <= 0f)
        {
            if (anim != null) anim.SetBool("Died", true);
            else DestroyMe();
        }
    }

    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}