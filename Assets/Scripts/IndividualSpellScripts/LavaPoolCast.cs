using UnityEngine;
public class LavaPoolCast : MonoBehaviour, SpellInterface
{
    private float tickDamage;
    private float duration = 15f;
    private float tickTimer;
    private bool isDying = false;
    private Animator anim;
    private SpellsList.Element elem;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        tickDamage = finalDamage * 0.45f;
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
        if (isDying) return;
        tickTimer += Time.deltaTime;
        if (tickTimer >= 1f)
        {
            tickTimer = 0f;
            Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position,5f, LayerMask.GetMask("Enemies"));
            for (int i = 0; i < enemies.Length; i++)
            {
                if (enemies[i].TryGetComponent(out EnemyAI ai))
                {
                    ai.TakeDamage(tickDamage, elem);
                }
            }
        }
        duration -= Time.deltaTime;
        if (duration <= 0f)
        {
            isDying = true;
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