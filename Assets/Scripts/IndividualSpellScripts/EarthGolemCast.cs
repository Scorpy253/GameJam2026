using System.Collections.Generic;
using UnityEngine;

public class EarthGolemCast : MonoBehaviour, SpellInterface
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float stopDistance = 0.5f;

    private float damage;
    private float duration = 12f;
    private float hitCooldown = 1f;
    private int dir = 1;
    private bool hasSpawned = false;
    private Animator anim;
    private SpellsList.Element elem;
    private LayerMask enemyLayer;
    private readonly Dictionary<EnemyAI, float> enemyCooldowns = new Dictionary<EnemyAI, float>();

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        anim = GetComponent<Animator>();
        enemyLayer = LayerMask.GetMask("Enemies");
        transform.rotation = Quaternion.identity;
        transform.position = (Vector2)caster.position + ((Vector2)aimDir).normalized * 1.5f;
        elem = element;
        hasSpawned = false;
    }

    public void OnSpawnComplete()
    {
        hasSpawned = true;
        if (anim != null) anim.SetBool("Spawned", true);
    }

    void Update()
    {
        if (!hasSpawned) return;

        Transform nearest = SpellHelper.FindNearestEnemy(transform.position, 10f, enemyLayer);
        if (nearest != null)
        {
            Vector2 toTarget = (Vector2)nearest.position - (Vector2)transform.position;
            float distance = toTarget.magnitude;

            if (distance > stopDistance)
            {
                transform.position = Vector2.MoveTowards(transform.position, nearest.position, moveSpeed * Time.deltaTime);
                UpdateDirection(toTarget, true);
            }
            else
            {
                UpdateDirection(toTarget, false);
            }
        }
        else
        {
            UpdateDirection(Vector2.zero, false);
        }

        duration -= Time.deltaTime;
        if (duration <= 0f)
        {
            DestroyMe();
        }
    }

    private void UpdateDirection(Vector2 input, bool isMoving)
    {
        if (!hasSpawned) return;

        if (input.sqrMagnitude > 0.01f)
        {
            if (Mathf.Abs(input.y) >= Mathf.Abs(input.x))
                dir = input.y < 0f ? 1 : 2;
            else
                dir = input.x < 0f ? 3 : 4;
        }

        if (anim != null)
        {
            anim.SetInteger("Direction", isMoving ? dir : 0);
            anim.SetInteger("Idling", dir);
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (!hasSpawned) return;

        EnemyAI ai = collision.GetComponentInParent<EnemyAI>();
        if (ai == null) return;

        if (enemyCooldowns.TryGetValue(ai, out float nextHitTime) && Time.time < nextHitTime)
            return;

        enemyCooldowns[ai] = Time.time + hitCooldown;
        ai.TakeDamage(damage, elem);
        Vector2 pushDir = ((Vector2)ai.transform.position - (Vector2)transform.position).normalized;
        ai.ApplyKnockback(pushDir, 7f, 0.2f);
    }

    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}