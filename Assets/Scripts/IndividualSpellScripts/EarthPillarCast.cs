using UnityEngine;

public class EarthPillarCast : MonoBehaviour, SpellInterface
{
    private float damage;
    private ParticleSystem child;
    private SpellsList.Element elem;

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        transform.rotation = Quaternion.identity;
        child = GetComponentInChildren<ParticleSystem>();
        Transform target = SpellHelper.FindNearestEnemy(caster.position, 8f, LayerMask.GetMask("Enemies"));
        elem = element;
        transform.position = target != null
            ? target.position
            : caster.position + ((Vector3)((Vector2)aimDir).normalized * 3.5f);
    }

    public void DealDamage()
    {
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 2f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i].TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(damage, elem);
                Vector2 pushDir = ((Vector2)enemies[i].position - (Vector2)transform.position).normalized;
                ai.ApplyKnockback(pushDir, 9f, 0.2f);
            }
        }
    }

    void DestroyMe()
    {
        if (child != null)
        {
            child.transform.SetParent(null);
            var main = child.main;
            main.stopAction = ParticleSystemStopAction.Destroy;
            //child.Play();
        }
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}