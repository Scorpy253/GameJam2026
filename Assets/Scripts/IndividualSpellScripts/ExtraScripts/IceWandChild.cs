using UnityEngine;

public class IceWandChild : MonoBehaviour
{
    private Transform casterRef;
    private Collider2D casterCollider;
    private SpriteRenderer casterSprite;
    private GameObject iceballPrefab;
    private float damage;
    private float orbitAngle;
    private float fireTimer = 0.6f;
    private float duration = 10f;

    public void Init(Transform caster, GameObject projectilePrefab, float dmg, float startAngle)
    {
        casterRef = caster;
        if (casterRef != null)
        {
            casterCollider = casterRef.GetComponent<Collider2D>();
            casterSprite = casterRef.GetComponentInChildren<SpriteRenderer>();
        }
        iceballPrefab = projectilePrefab;
        damage = dmg;
        orbitAngle = startAngle;
    }

    private Vector2 GetCasterCenter()
    {
        if (casterCollider != null && casterCollider.enabled)
            return casterCollider.bounds.center;
        if (casterSprite != null)
            return casterSprite.bounds.center;
        return casterRef.position;
    }

    void Update()
    {
        if (casterRef == null)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
            return;
        }

        orbitAngle += 140f * Time.deltaTime;
        float rad = orbitAngle * Mathf.Deg2Rad;
        Vector2 offset = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * 1.4f;
        transform.position = GetCasterCenter() + offset;

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            fireTimer = 1.1f;
            Transform target = SpellHelper.FindNearestEnemy(transform.position, 9f, LayerMask.GetMask("Enemies"));
            if (target != null && iceballPrefab != null)
            {
                Vector2 dir = ((Vector2)target.position - (Vector2)transform.position).normalized;
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                GameObject proj = Instantiate(iceballPrefab, transform.position, Quaternion.Euler(0f, 0f, angle));
                proj.GetComponent<SpellInterface>()?.OnCasting(dir, damage, this.transform, SpellsList.Element.Water);
            }
        }

        duration -= Time.deltaTime;
        if (duration <= 0f)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }
}