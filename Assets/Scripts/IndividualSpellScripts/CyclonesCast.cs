using UnityEngine;

public class CyclonesCast : MonoBehaviour, SpellInterface
{
    private float tickDamage;
    private Vector2 velocity;
    private float duration = 5f;
    private float tickTimer;
    private bool isDying = false;
    private Animator anim;
    private SpellsList.Element elem;
    private Vector3 initialScale;

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        tickDamage = finalDamage * 0.3f;
        anim = GetComponent<Animator>();
        initialScale = new Vector3(Mathf.Abs(transform.localScale.x), Mathf.Abs(transform.localScale.y), transform.localScale.z);
        transform.localScale = initialScale;
        transform.rotation = Quaternion.identity;
        velocity = ((Vector2)aimDir).normalized * 1.5f;
        elem = element;
    }

    void Update()
    {
        if (isDying) return;

        SpellHelper.MoveDirectionP(transform, ref velocity, 0f, 0f, Time.deltaTime);
        transform.rotation = Quaternion.identity;
        transform.localScale = initialScale;

        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 4.5f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            enemies[i].position = Vector2.MoveTowards(enemies[i].position, transform.position, 4f * Time.deltaTime);
        }

        tickTimer += Time.deltaTime;
        if (tickTimer >= 0.5f)
        {
            tickTimer = 0f;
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