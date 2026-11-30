using System.Collections.Generic;
using UnityEngine;
public class LightningSpearCast : MonoBehaviour, SpellInterface
{
    private float damage;
    private Vector2 velocity;
    private int splitsLeft = 5;
    private float lifeTime = 3f;
    private HashSet<Transform> ignoredEnemies = new HashSet<Transform>();
    private SpellsList.Element elem;
    private Animator anim;
    private bool isDying;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        velocity = ((Vector2)aimDir).normalized * 15f;
        elem = element;
        lifeTime = 3f;
        isDying = false;
    }
    public void InitSplit(Vector2 dir, float splitDamage, int remainingSplits, HashSet<Transform> alreadyHit, SpellsList.Element element)
    {
        damage = splitDamage;
        velocity = dir.normalized * 15f;
        splitsLeft = remainingSplits;
        ignoredEnemies = new HashSet<Transform>(alreadyHit);
        elem = element;
        lifeTime = 3f;
        isDying = false;
    }
    private void Update()
    {
        if (isDying) return;
        SpellHelper.MoveDirectionP(transform, ref velocity, 15f, 0f, Time.deltaTime);
        Transform[] hits = SpellHelper.FindEnemiesInRadius(transform.position, 0.7f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null || ignoredEnemies.Contains(hits[i])) continue;
            Transform hitEnemy = hits[i];
            ignoredEnemies.Add(hitEnemy);
            if (hitEnemy.TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(damage, elem);
            }
            if (splitsLeft > 0)
            {
                Transform[] nearby = SpellHelper.FindEnemiesInRadius(hitEnemy.position, 7f, LayerMask.GetMask("Enemies"));
                List<Transform> validTargets = new List<Transform>();
                for (int j = 0; j < nearby.Length; j++)
                {
                    if (nearby[j] != null && !ignoredEnemies.Contains(nearby[j]))
                        validTargets.Add(nearby[j]);
                }
                // Sort nearest-first so the spear bounces to the closest enemies
                Vector2 origin = hitEnemy.position;
                validTargets.Sort((a, b) =>
                    ((Vector2)a.position - origin).sqrMagnitude.CompareTo(((Vector2)b.position - origin).sqrMagnitude));
                int count = Mathf.Min(2, validTargets.Count);
                for (int j = 0; j < count; j++)
                {
                    Vector2 splitDir = (Vector2)validTargets[j].position - origin;
                    if (splitDir.sqrMagnitude < 0.001f) splitDir = velocity;
                    float angle = Mathf.Atan2(splitDir.y, splitDir.x) * Mathf.Rad2Deg;
                    GameObject copy = Instantiate(gameObject, origin, Quaternion.Euler(0f, 0f, angle));
                    copy.GetComponent<LightningSpearCast>().InitSplit(splitDir, damage * 0.75f, splitsLeft - 1, ignoredEnemies, elem);
                }
            }
            TriggerDeath();
            return;
        }
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0f)
        {
            TriggerDeath();
        }
    }
    private void TriggerDeath()
    {
        isDying = true;
        if (anim != null)
            anim.SetBool("Died", true);
        else
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }
    public void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}