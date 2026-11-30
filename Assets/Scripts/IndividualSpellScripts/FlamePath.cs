using System.Collections.Generic;
using UnityEngine;

public class FlamePathCast : MonoBehaviour, SpellInterface
{
    private struct TrailPoint
    {
        public Vector3 position;
        public float timeLeft;
    }

    private int buffId = -1;
    private float duration = 8f;
    private float trailLifetime = 2.5f;
    private float damage;
    private float tickTimer;
    private bool expired;
    private Transform casterRef;
    private TrailRenderer trail;
    private readonly List<TrailPoint> points = new List<TrailPoint>();
    private readonly HashSet<EnemyAI> hitThisTick = new HashSet<EnemyAI>();
    private SpellsList.Element elem;
    private LayerMask enemyMask;

    private void Awake()
    {
        enemyMask = LayerMask.GetMask("Enemies");
    }
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage * 0.35f;
        casterRef = caster;
        elem = element;
        trail = GetComponent<TrailRenderer>();
        if (trail != null)
        {
            trail.time = trailLifetime;
            trail.autodestruct = true;
        }
        transform.rotation = Quaternion.identity;
        transform.position = caster.position;
        points.Add(new TrailPoint { position = transform.position, timeLeft = trailLifetime });
        buffId = CastInputUI.RegisterBuff(Resources.Load<Sprite>("SpellIcons/Flame Path"), duration);
    }
    private void Update()
    {
        for (int i = points.Count - 1; i >= 0; i--)
        {
            TrailPoint tp = points[i];
            tp.timeLeft -= Time.deltaTime;
            if (tp.timeLeft <= 0f)
            {
                points.RemoveAt(i);
            }
            else
            {
                points[i] = tp;
            }
        }
        if (!expired)
        {
            if (casterRef != null)
            {
                transform.position = casterRef.position;
            }
            if (points.Count == 0 || Vector3.Distance(points[points.Count - 1].position, transform.position) >= 0.4f)
            {
                points.Add(new TrailPoint { position = transform.position, timeLeft = trailLifetime });
            }
            duration -= Time.deltaTime;
            CastInputUI.UpdateBuff(buffId, duration);
            if (duration <= 0f)
            {
                expired = true;
                if (trail != null)
                {
                    trail.emitting = false;
                }
            }
        }
        tickTimer += Time.deltaTime;
        if (tickTimer >= 0.5f)
        {
            tickTimer = 0f;
            hitThisTick.Clear();
            for (int p = 0; p < points.Count; p++)
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(points[p].position, 0.8f, enemyMask);
                for (int i = 0; i < hits.Length; i++)
                {
                    if (hits[i].TryGetComponent(out EnemyAI ai) && hitThisTick.Add(ai))
                    {
                        ai.TakeDamage(damage, elem);
                    }
                }
            }
        }
        if (expired && points.Count == 0 && trail == null)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }
}