using UnityEngine;

public class EarthWallCast : MonoBehaviour, SpellInterface
{
    private float duration = 10f;
    private bool isDying = false;
    private Animator anim;
    private Collider2D wallCollider;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        anim = GetComponent<Animator>();
        wallCollider = GetComponent<Collider2D>();

        Vector2 dir = ((Vector2)aimDir).normalized;
        if (dir == Vector2.zero) dir = Vector2.up;
        transform.position = (Vector2)caster.position + dir * 2.5f;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
    void Update()
    {
        if (isDying) return;

        duration -= Time.deltaTime;
        if (duration <= 0f)
        {
            isDying = true;
            if (wallCollider != null) wallCollider.enabled = false;
            DestroyMe();
        }
    }
    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}