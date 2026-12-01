using UnityEngine;

public class FireBlastCast : MonoBehaviour, SpellInterface
{
    private float damage;
    private Vector2 dir;
    private Transform casterRef;
    private Animator anim;
    private SpellsList.Element element1;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage*0.8f;
        casterRef = caster;
        anim = GetComponent<Animator>();
        dir = SpellHelper.AutoAimTransform(transform, caster.position, aimDir, 8f, LayerMask.GetMask("Enemies"));
        element1 = element;
    }

    public void DealDamage()
    {
        Transform[] enemies = SpellHelper.FindEnemiesInCone(casterRef.position, dir, 4f, 75f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i].TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(damage, element1);
            }
            
        }
        if (casterRef.TryGetComponent(out Rigidbody2D rb))
        {
            rb.AddForce(-dir * 12f, ForceMode2D.Impulse);
        }
        anim.SetBool("Died", true);
    }
    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}