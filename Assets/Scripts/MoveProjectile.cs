using UnityEngine;
using UnityEngine.Rendering.Universal;

public class MoveProjectile : MonoBehaviour
{
    private float timealive = 0f;
    public Vector3 TargetDirection;
    private float speed = 3f;
    public int damage;
    private Rigidbody2D rb;
    public float speedModifier = 1f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Vector2 dir = ((Vector2)TargetDirection).normalized;
        if (dir != Vector2.zero)
            transform.right = dir;
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = dir * speed;
        }
        AttachHostileGlow();
    }
    public void SlowDown(float modifier)
    {
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = ((Vector2)TargetDirection).normalized * speed * modifier;
        }
    }    
    private void AttachHostileGlow()
    {
        Light2D glow = GetComponentInChildren<Light2D>();
        if (glow == null)
        {
            GameObject lightObj = new GameObject("BulletRedGlow");
            lightObj.transform.SetParent(transform, false);
            glow = lightObj.AddComponent<Light2D>();
            glow.lightType = Light2D.LightType.Point;
        }
        glow.color = new Color(1f, 0.05f, 0.05f, 1f);
        glow.intensity = 2.5f;
        glow.pointLightInnerRadius = 0.25f;
        glow.pointLightOuterRadius = 0.9f;
        glow.falloffIntensity = 0.25f;
    }

    void Update()
    {
        if (rb == null)
            transform.position += TargetDirection.normalized *(speed * speedModifier) * Time.deltaTime;

        timealive += Time.deltaTime;
        if (timealive >= 7f)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerInformation playerInfo = collision.GetComponentInParent<PlayerInformation>();
            if (playerInfo != null)
                playerInfo.TakeDamage(damage, transform);
            Destroy(gameObject);
        }
        else if (((1 << collision.gameObject.layer) & LayerMask.GetMask("Walls")) != 0)
        {
            Destroy(gameObject);
        }
    }
}