using System.Collections.Generic;
using UnityEngine;

public class CrystalGuardCast : MonoBehaviour, SpellInterface
{
    [SerializeField] private float orbitRadius = 1.2f;
    [SerializeField] private ParticleSystem breakBurstPS;

    private float damage;
    private Transform casterRef;
    private int charges = 3;
    private float duration = 20f;
    private SpellsList.Element elem;
    private readonly List<Transform> crystals = new List<Transform>();
    private int buffId = -1;

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        casterRef = caster;
        elem = element;
        transform.rotation = Quaternion.identity;

        if (breakBurstPS == null)
            breakBurstPS = GetComponentInChildren<ParticleSystem>();

        caster.GetComponent<PlayerInformation>().ApplyCG(gameObject);
        buffId = CastInputUI.RegisterBuff(Resources.Load<Sprite>("SpellIcons/Crystal Guard"), duration);
        SetupCrystals();
    }

    private void SetupCrystals()
    {
        crystals.Clear();
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform t = transform.GetChild(i);
            if (breakBurstPS != null && t == breakBurstPS.transform)
                continue;

            crystals.Add(t);
        }

        charges = crystals.Count > 0 ? crystals.Count : 3;

        for (int i = 0; i < crystals.Count; i++)
        {
            float angleRad = (90f + i * (360f / crystals.Count)) * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0f) * orbitRadius;
            crystals[i].localPosition = offset;
            crystals[i].rotation = Quaternion.identity;
        }
    }

    private void Update()
    {
        if (casterRef == null)
        {
            CastInputUI.UpdateBuff(buffId, 0f);
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
            return;
        }

        transform.position = casterRef.position;

        duration -= Time.deltaTime;
        CastInputUI.UpdateBuff(buffId, duration);
        if (duration <= 0f)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }

    public bool AbsorbHit(Transform attacker)
    {
        if (charges <= 0) return false;
        charges--;
        RemoveOneCrystal();

        if (attacker != null && attacker.TryGetComponent(out EnemyAI ai))
        {
            ai.TakeDamage(damage, elem);
            Vector2 pushDir = ((Vector2)attacker.position - (Vector2)transform.position).normalized;
            ai.ApplyKnockback(pushDir, 8f, 0.2f);
        }

        if (breakBurstPS != null)
            breakBurstPS.Play();

        if (charges <= 0)
        {
            CastInputUI.UpdateBuff(buffId, 0f);
            if (breakBurstPS != null && breakBurstPS.transform != transform)
            {
                breakBurstPS.transform.SetParent(null);
                var main = breakBurstPS.main;
                main.stopAction = ParticleSystemStopAction.Destroy;
            }
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
        return true;
    }

    private void RemoveOneCrystal()
    {
        if (crystals.Count == 0) return;

        int lastIndex = crystals.Count - 1;
        Transform crystal = crystals[lastIndex];
        crystals.RemoveAt(lastIndex);

        if (crystal != null)
        {
            ParticleSystem ps = crystal.GetComponentInChildren<ParticleSystem>();
            if (ps != null)
            {
                ps.transform.SetParent(null);
                var main = ps.main;
                main.stopAction = ParticleSystemStopAction.Destroy;
                ps.Play();
            }
            Destroy(crystal.gameObject);
        }
    }
}