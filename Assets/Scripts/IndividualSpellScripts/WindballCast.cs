using UnityEngine;

public class WindballCast : MonoBehaviour, SpellInterface
{
    private float duration = 10f;
    private float damage;
    private bool detonated;
    private Animator anim;
    private Vector2 target;
    private Transform casterRef;
    private SpellsList.Element elem;

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        anim = GetComponent<Animator>();
        casterRef = caster;
        Vector2 dir = ((Vector2)aimDir).normalized;
        if (dir == Vector2.zero) dir = Vector2.right;
        transform.right = dir;
        target = dir * 12f;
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

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 1f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < hits.Length; i++)
        {
            hits[i].GetComponent<EnemyAI>()?.TakeDamage(damage, elem);
        }
        if (hits.Length > 0 && casterRef != null)
        {
            casterRef.GetComponent<PlayerInputs>()?.ApplySpeedBuff(2.5f, 3f);
        }
        anim.SetBool("Died", true);
    }
}