using System.Collections.Generic;
using UnityEngine;
public class SlowingAuraCast : MonoBehaviour, SpellInterface
{
    private Transform casterRef;
    private float duration = 10f;
    private float auraRadius = 4.5f;
    private float slowFactor = 0.45f;
    private readonly HashSet<Rigidbody2D> slowedBodies = new HashSet<Rigidbody2D>();
    private int buffId = -1;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        casterRef = caster;
        transform.rotation = Quaternion.identity;
        buffId = CastInputUI.RegisterBuff(Resources.Load<Sprite>("SpellIcons/Slowing Aura"), duration);
    }
    void Update()
    {
        if (casterRef == null)
        {
            CastInputUI.UpdateBuff(buffId, 0f);
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
            return;
        }
        transform.position = casterRef.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, auraRadius, LayerMask.GetMask("EnemyProjectiles"));
        for (int i = 0; i < hits.Length; i++)
        {
            Rigidbody2D rb = hits[i].attachedRigidbody;
            if (rb != null && !slowedBodies.Contains(rb))
            {
                slowedBodies.Add(rb);
                rb.linearVelocity *= slowFactor;
            }
        }
        duration -= Time.deltaTime;
        CastInputUI.UpdateBuff(buffId, duration);
        if (duration <= 0f)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }
}