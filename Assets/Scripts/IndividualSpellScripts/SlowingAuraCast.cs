using System.Collections.Generic;
using UnityEngine;
public class SlowingAuraCast : MonoBehaviour, SpellInterface
{
    private Transform casterRef;
    private float duration = 10f;
    private float auraRadius = 4.5f;
    private float slowFactor = 0.0015f;
    private readonly HashSet<MoveProjectile> slowedBodies = new HashSet<MoveProjectile>();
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
            MoveProjectile proj = hits[i].GetComponent<MoveProjectile>();
            if (proj != null && !slowedBodies.Contains(proj))
            {
                slowedBodies.Add(proj);
                proj.speedModifier = slowFactor;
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