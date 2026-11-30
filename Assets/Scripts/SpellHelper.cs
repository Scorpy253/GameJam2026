using System.Collections.Generic;
using UnityEngine;

public static class SpellHelper
{
    public static Transform FindNearestEnemy(Vector2 origin, float range, LayerMask enemyLayer)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, range, enemyLayer);
        Transform nearest = null;
        float minDist = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            Transform enemyRoot = ResolveRoot(hits[i]);
            float dist = ((Vector2)enemyRoot.position - origin).sqrMagnitude;
            if (dist < minDist)
            {
                minDist = dist;
                nearest = enemyRoot;
            }
        }
        return nearest;
    }

    public static Vector2 GetAutoAimDirection(Vector2 origin, Vector2 fallbackDir, float searchRange, LayerMask enemyLayer)
    {
        Transform nearest = FindNearestEnemy(origin, searchRange, enemyLayer);
        return nearest != null
            ? ((Vector2)nearest.position - origin).normalized
            : fallbackDir.normalized;
    }
    public static void DetachAudio(Transform source)
    {
        AudioSource audio = source.GetComponent<AudioSource>();
        if (audio != null && audio.isPlaying && audio.clip != null)
        {
            GameObject tempAudioObj = new GameObject(source.name + "_Audio");
            tempAudioObj.transform.position = source.position;

            AudioSource copy = tempAudioObj.AddComponent<AudioSource>();
            copy.clip = audio.clip;
            copy.outputAudioMixerGroup = audio.outputAudioMixerGroup != null
                ? audio.outputAudioMixerGroup
                : (MusicManager.Instance != null ? MusicManager.Instance.sfxGroup : null);
            copy.volume = audio.volume;
            copy.pitch = audio.pitch;
            copy.spatialBlend = audio.spatialBlend;
            copy.time = audio.time;
            copy.Play();

            float remaining = (copy.clip.length - copy.time) / Mathf.Max(0.01f, copy.pitch);
            Object.Destroy(tempAudioObj, remaining + 0.05f);
        }
    }
    public static Vector2 AutoAimTransform(Transform spellTransform, Vector2 origin, Vector2 fallbackDir, float searchRange, LayerMask enemyLayer)
    {
        Vector2 dir = GetAutoAimDirection(origin, fallbackDir, searchRange, enemyLayer);
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        spellTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        return dir;
    }

    public static Transform[] FindEnemiesInRadius(Vector2 origin, float range, LayerMask enemyLayer)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, range, enemyLayer);
        Transform[] enemies = new Transform[hits.Length];
        for (int i = 0; i < hits.Length; i++)
        {
            enemies[i] = ResolveRoot(hits[i]);
        }
        return enemies;
    }

    public static Transform[] FindEnemiesInRadiusAutoAim(Vector2 origin, Vector2 fallbackDir, float searchRange, float explosionRadius, LayerMask enemyLayer, out Vector2 impactPoint, float fallbackOffset = 3f)
    {
        Transform nearest = FindNearestEnemy(origin, searchRange, enemyLayer);
        impactPoint = nearest != null
            ? (Vector2)nearest.position
            : origin + fallbackDir.normalized * fallbackOffset;

        return FindEnemiesInRadius(impactPoint, explosionRadius, enemyLayer);
    }

    public static Transform[] FindEnemiesInCone(Vector2 origin, Vector2 direction, float range, float coneAngle, LayerMask enemyLayer)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, range, enemyLayer);
        Vector2 forward = direction.normalized;
        float cosThreshold = Mathf.Cos(coneAngle * 0.5f * Mathf.Deg2Rad);

        List<Transform> valid = new List<Transform>(hits.Length);
        for (int i = 0; i < hits.Length; i++)
        {
            Transform enemyRoot = ResolveRoot(hits[i]);
            Vector2 toEnemy = ((Vector2)enemyRoot.position - origin).normalized;
            if (Vector2.Dot(forward, toEnemy) >= cosThreshold)
            {
                valid.Add(enemyRoot);
            }
        }
        return valid.ToArray();
    }

    public static Transform[] FindEnemiesInConeAutoAim(Vector2 origin, Vector2 fallbackDir, float range, float coneAngle, LayerMask enemyLayer, out Vector2 resolvedDir)
    {
        resolvedDir = GetAutoAimDirection(origin, fallbackDir, range, enemyLayer);
        return FindEnemiesInCone(origin, resolvedDir, range, coneAngle, enemyLayer);
    }

    public static Transform[] FindEnemiesInLine(Vector2 origin, Vector2 direction, float length, float width, LayerMask enemyLayer)
    {
        Vector2 forward = direction.normalized;
        float angle = Mathf.Atan2(forward.y, forward.x) * Mathf.Rad2Deg;
        Vector2 center = origin + forward * (length * 0.5f);

        Collider2D[] hits = Physics2D.OverlapBoxAll(center, new Vector2(length, width), angle, enemyLayer);
        Transform[] enemies = new Transform[hits.Length];
        for (int i = 0; i < hits.Length; i++)
        {
            enemies[i] = ResolveRoot(hits[i]);
        }
        return enemies;
    }

    public static Transform[] FindEnemiesInLineAutoAim(Vector2 origin, Vector2 fallbackDir, float length, float width, LayerMask enemyLayer, out Vector2 resolvedDir)
    {
        resolvedDir = GetAutoAimDirection(origin, fallbackDir, length, enemyLayer);
        return FindEnemiesInLine(origin, resolvedDir, length, width, enemyLayer);
    }

    public static void DamageAndKnockbackRadius(SpellsList.Element element,Vector2 origin, float range, float damage, float knockbackForce, LayerMask enemyLayer, float knockbackDuration = 0.2f)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, range, enemyLayer);
        for (int i = 0; i < hits.Length; i++)
        {
            Transform enemyRoot = ResolveRoot(hits[i]);
            if (enemyRoot.TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(damage,element);
                if (knockbackForce > 0f)
                {
                    Vector2 pushDir = ((Vector2)enemyRoot.position - origin).normalized;
                    ai.ApplyKnockback(pushDir, knockbackForce, knockbackDuration);
                }
            }
        }
    }

    public static void MoveDirectionP(Transform proj, ref Vector2 velocity, float speed, float gravity, float dt)
    {
        velocity.y -= gravity * dt;
        proj.position += (Vector3)(velocity * dt);
        if (velocity.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
            proj.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    public static void HomeToward(Transform proj, Transform target, ref Vector2 velocity, float speed, float turnRate, float curveAmplitude, float curveFrequency, float timeAlive, float dt)
    {
        if (target != null)
        {
            Vector2 desiredDir = ((Vector2)target.position - (Vector2)proj.position).normalized;
            Vector2 currentDir = velocity.sqrMagnitude > 0.001f ? velocity.normalized : desiredDir;
            float maxRadians = turnRate * Mathf.Deg2Rad * dt;
            Vector2 newDir = Vector3.RotateTowards(currentDir, desiredDir, maxRadians, 0f);
            velocity = newDir * speed;
        }
        else if (velocity.sqrMagnitude < 0.001f)
        {
            velocity = (Vector2)proj.right * speed;
        }

        Vector2 perpendicular = new Vector2(-velocity.y, velocity.x).normalized;
        float waveOffset = Mathf.Cos(timeAlive * curveFrequency) * curveAmplitude;
        Vector2 finalMove = (velocity + perpendicular * waveOffset) * dt;
        proj.position += (Vector3)finalMove;

        if (velocity.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
            proj.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    private static Transform ResolveRoot(Collider2D hit)
    {
        return hit.attachedRigidbody != null ? hit.attachedRigidbody.transform : hit.transform;
    }
}