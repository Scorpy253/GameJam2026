using UnityEngine;

public class GaleForceCast : MonoBehaviour, SpellInterface
{
    private float duration = 5f;
    private bool detonated;
    private Animator anim;

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        anim = GetComponent<Animator>();
        transform.rotation = Quaternion.identity;
        Transform target = SpellHelper.FindNearestEnemy(caster.position, 8f, LayerMask.GetMask("Enemies"));
        transform.position = target != null ? target.position : caster.position;
    }

    void Update()
    {
        if (detonated) return;
        duration -= Time.deltaTime;
        if (duration <= 0)
        {
            detonated = true;
            anim.SetBool("Died", true);
        }
    }

    public void DealDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 4f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < hits.Length; i++)
        {
            EnemyAI ai = hits[i].GetComponent<EnemyAI>();
            if (ai != null)
            {
                Vector2 pushDir = ((Vector2)hits[i].transform.position - (Vector2)transform.position).normalized;
                ai.ApplyKnockback(pushDir, 26f, 0.35f);
            }
        }
    }

    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}