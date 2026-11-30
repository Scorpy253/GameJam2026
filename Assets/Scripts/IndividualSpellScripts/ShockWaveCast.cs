using UnityEngine;
public class ShockwaveCast : MonoBehaviour, SpellInterface
{
    private float damage;
    private SpellsList.Element elem;
    private Transform targetCaster;
    private Animator animator;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        elem = element;
        targetCaster = caster;
        transform.rotation = Quaternion.identity;
        if (targetCaster != null)
            transform.position = targetCaster.position;
        animator = GetComponent<Animator>();
    }
    private void LateUpdate()
    {
        if (targetCaster != null)
            transform.position = targetCaster.position;
    }
    public void DealDamage()
    {
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 8f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i].TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(damage, elem);
                Vector2 pushDir = ((Vector2)enemies[i].position - (Vector2)transform.position).normalized;
                ai.ApplyKnockback(pushDir, 15f, 1f);
            }
        }
        animator.SetBool("Died", true);
    }
    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}