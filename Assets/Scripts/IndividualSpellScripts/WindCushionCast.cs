using UnityEngine;
public class WindCushionCast : MonoBehaviour, SpellInterface
{
    private Transform casterRef;
    private float duration = 10f;
    private Animator anim;
    private ParticleSystem child;
    private int buffId = -1;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        casterRef = caster;
        anim = GetComponent<Animator>();
        child = GetComponent<ParticleSystem>();
        transform.rotation = Quaternion.identity;
        caster.GetComponent<PlayerInformation>().ApplyWC(gameObject);
        buffId = CastInputUI.RegisterBuff(Resources.Load<Sprite>("SpellIcons/Wind Cushion"), duration);
    }
    void Update()
    {
        if (casterRef == null)
        {
            CastInputUI.UpdateBuff(buffId, 0f);
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
            return;
        }
        transform.position = casterRef.position;
        duration -= Time.deltaTime;
        CastInputUI.UpdateBuff(buffId, duration);
        if (duration <= 0f)
        {
            DestroyMe();
        }
    }
    public void TriggerCushion()
    {
        CastInputUI.UpdateBuff(buffId, 0f);
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 3.5f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i].TryGetComponent(out EnemyAI ai))
            {
                Vector2 pushDir = ((Vector2)enemies[i].position - (Vector2)transform.position).normalized;
                ai.ApplyKnockback(pushDir, 13f, 0.25f);
            }
        }
        if (anim != null) anim.SetTrigger("Pop");
        else DestroyMe();
    }
    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}