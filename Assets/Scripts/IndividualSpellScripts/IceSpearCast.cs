using UnityEngine;
public class IceSpearCast : MonoBehaviour, SpellInterface
{
    private float duration = 10f;
    private float damage;
    private bool detonated;
    private Animator anim;
    private Vector2 target;
    private SpellsList.Element elem;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        anim = GetComponent<Animator>();
        Vector2 dir = ((Vector2)aimDir).normalized;
        if (dir == Vector2.zero) dir = Vector2.right;
        transform.right = dir;
        target = dir * 15f;
        elem = element;
    }
    void Update()
    {
        if (detonated) return;
        SpellHelper.MoveDirectionP(transform, ref target, 0, 0, Time.deltaTime);
        duration -= Time.deltaTime;
        if (duration <= 0)
        {
            detonated = true;
            GetComponent<CircleCollider2D>().enabled = false;
            anim.SetBool("Died", true);
        }
    }
    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (detonated || ((1 << collision.gameObject.layer) & LayerMask.GetMask("Enemies", "Walls")) == 0) return;
        detonated = true;
        GetComponent<CircleCollider2D>().enabled = false;
        EnemyAI ai = collision.GetComponent<EnemyAI>();
        if (ai != null)
        {
            ai.TakeDamage(damage, elem);
            ai.ApplySlow(0f, 2f);
        }
        anim.SetBool("Died", true);
    }
}