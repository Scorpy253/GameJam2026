using System.Collections.Generic;
using UnityEngine;
public class ThunderStormCast : MonoBehaviour, SpellInterface
{
    public GameObject thunderBoltChildPrefab;
    [SerializeField] private int wavesRemaining = 8;
    [SerializeField] private int strikesPerWave = 3;
    [SerializeField] private float strikeInterval = 1.5f;
    [SerializeField] private float mapScanRadius = 100f;
    [Header("Storm Filter")]
    [SerializeField] private Color stormTint = new Color(0.05f, 0.06f, 0.1f, 1f);
    [SerializeField] private float vignetteIntensity = 0.45f;
    [SerializeField] private float chromaticIntensity = 0.1f;
    private float boltDamage;
    private float spawnTimer;
    private SpellsList.Element elem;
    private LayerMask enemyLayer;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        boltDamage = finalDamage * 0.45f;
        transform.rotation = Quaternion.identity;
        elem = element;
        enemyLayer = LayerMask.GetMask("Enemies");
        float stormDuration = Mathf.Max(0.5f, (wavesRemaining - 1) * strikeInterval);
        FeedbackManager.Overlay(stormTint, vignetteIntensity, chromaticIntensity, stormDuration, 0.35f, 0.6f);
    }
    private void Update()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f && wavesRemaining > 0)
        {
            spawnTimer = strikeInterval;
            wavesRemaining--;
            StrikeEnemies();
        }
        if (wavesRemaining <= 0)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }
    private void StrikeEnemies()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(Vector2.zero, mapScanRadius, enemyLayer);
        if (hits.Length == 0) return;
        List<Transform> targets = new List<Transform>(hits.Length);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] != null && hits[i].gameObject.activeInHierarchy)
                targets.Add(hits[i].transform);
        }
        int count = Mathf.Min(strikesPerWave, targets.Count);
        for (int i = 0; i < count; i++)
        {
            int randIndex = Random.Range(i, targets.Count);
            Transform picked = targets[randIndex];
            targets[randIndex] = targets[i];
            GameObject bolt = Instantiate(thunderBoltChildPrefab, picked.position, Quaternion.identity);
            if (bolt.TryGetComponent(out ThunderBoltChild child))
                child.Init(boltDamage, elem);
        }
    }
}