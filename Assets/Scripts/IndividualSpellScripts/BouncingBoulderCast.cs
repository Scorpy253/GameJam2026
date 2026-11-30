using System.Collections.Generic;
using UnityEngine;

public class BouncingBoulderCast : MonoBehaviour, SpellInterface
{
    private float damage;
    private Vector2 velocity;
    private float speed = 9f;
    private float spinSpeed = 360f;
    private float duration = 12f;
    private float boulderRadius = 0.8f;
    private readonly Dictionary<Transform, float> hitCooldowns = new Dictionary<Transform, float>();
    private readonly List<Transform> keysBuffer = new List<Transform>();
    private SpellsList.Element elem;

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        Vector2 dir = ((Vector2)aimDir).normalized;
        if (dir == Vector2.zero) dir = Vector2.right;
        velocity = dir * speed;
        elem = element;
    }

    void Update()
    {
        UpdateCooldowns();
        MoveAndBounceOffWalls();
        transform.Rotate(0f, 0f, -spinSpeed * Time.deltaTime);

        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 0.8f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (hitCooldowns.ContainsKey(enemies[i])) continue;

            hitCooldowns[enemies[i]] = 0.35f;
            if (enemies[i].TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(damage, elem);
                ai.ApplyKnockback(velocity.normalized, 10f, 0.25f);
            }

            float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            velocity = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle)) * speed;
            break;
        }

        duration -= Time.deltaTime;
        if (duration <= 0f)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }

    private void MoveAndBounceOffWalls()
    {
        float stepDistance = velocity.magnitude * Time.deltaTime;
        if (stepDistance <= 0f) return;

        Vector2 dir = velocity.normalized;
        RaycastHit2D hit = Physics2D.CircleCast(transform.position, boulderRadius, dir, stepDistance, LayerMask.GetMask("Walls"));

        if (hit.collider != null)
        {
            transform.position = hit.centroid + hit.normal * 0.02f;
            velocity = Vector2.Reflect(velocity, hit.normal).normalized * speed;
        }
        else
        {
            SpellHelper.MoveDirectionP(transform, ref velocity, 0f, 0f, Time.deltaTime);
        }
    }

    private void UpdateCooldowns()
    {
        keysBuffer.Clear();
        foreach (Transform key in hitCooldowns.Keys) keysBuffer.Add(key);
        for (int i = 0; i < keysBuffer.Count; i++)
        {
            Transform t = keysBuffer[i];
            hitCooldowns[t] -= Time.deltaTime;
            if (hitCooldowns[t] <= 0f) hitCooldowns.Remove(t);
        }
    }
}