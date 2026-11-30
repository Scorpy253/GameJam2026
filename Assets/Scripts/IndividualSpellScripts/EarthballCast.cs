using UnityEngine;

public class EarthballCast : MonoBehaviour, SpellInterface
{
    private float duration = 10f;
    private float damage;
    private bool detonated;
    private Animator anim;
    private Vector2 target;
    private bool move = false;
    private SpellsList.Element element1;

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        anim = GetComponent<Animator>();
        Vector2 dir = ((Vector2)aimDir).normalized;
        if (dir == Vector2.zero) dir = Vector2.right;

        transform.right = dir;
        target = dir * 12f;
        element1 = element;
    }

    void Update()
    {
        if (detonated || !move) return;

        SpellHelper.MoveDirectionP(transform, ref target, 0, 0, Time.deltaTime);
        duration -= Time.deltaTime;
        if (duration <= 0)
        {
            detonated = true;
            if (TryGetComponent(out CircleCollider2D col)) col.enabled = false;
            if (anim != null) anim.SetBool("Died", true);
            else DestroyMe();
        }
    }

    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
    void StartMove() => move = true;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (detonated || ((1 << collision.gameObject.layer) & LayerMask.GetMask("Enemies", "Walls")) == 0) return;

        detonated = true;
        if (TryGetComponent(out CircleCollider2D col)) col.enabled = false;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 1.4f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(damage, element1);
                ai.ApplyKnockback(target.normalized, 12f, 0.25f);
            }
        }

        if (anim != null) anim.SetBool("Died", true);
        else DestroyMe();
    }
}