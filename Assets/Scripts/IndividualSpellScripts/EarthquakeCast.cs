using UnityEngine;

public class EarthquakeCast : MonoBehaviour, SpellInterface
{
    private float duration = 10f;
    private float damage;
    private float pulseTimer;
    private Transform casterRef;
    private SpellsList.Element elem;
    private AudioSource audio;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage * 0.4f;
        casterRef = caster;
        transform.rotation = Quaternion.identity;
        elem = element;
        audio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (casterRef != null)
        {
            transform.position = casterRef.position;
        }

        pulseTimer += Time.deltaTime;
        if (pulseTimer >= 2f)
        {
            pulseTimer = 0f;
            CameraShake();
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 10f, LayerMask.GetMask("Enemies"));
            for (int i = 0; i < hits.Length; i++)
            {
                EnemyAI ai = hits[i].GetComponent<EnemyAI>();
                if (ai != null)
                {
                    ai.TakeDamage(damage, elem);
                    Vector2 pushDir = ((Vector2)hits[i].transform.position - (Vector2)transform.position).normalized;
                    ai.ApplyKnockback(pushDir, 8f, 0.2f);
                }
            }
            audio.Play();
        }

        duration -= Time.deltaTime;
        if (duration <= 0)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }

    void CameraShake()
    {
        FeedbackManager.Shake(0.03f, 0.3f);
    }
}