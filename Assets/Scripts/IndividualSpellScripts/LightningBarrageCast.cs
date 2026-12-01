using UnityEngine;
public class LightningBarrageCast : MonoBehaviour, SpellInterface
{
    [SerializeField] private GameObject lightningWavePrefab;
    [SerializeField] private int wavesCount = 8;
    [SerializeField] private float spawnRadius = 1.5f;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        Vector2 center = caster != null ? (Vector2)caster.position : (Vector2)transform.position;
        transform.position = center;
        transform.rotation = Quaternion.identity;
        if (lightningWavePrefab != null)
        {
            float angleStep = 360f / wavesCount;
            for (int i = 0; i < wavesCount; i++)
            {
                float angleRad = (i * angleStep) * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
                Vector2 spawnPos = center + dir * spawnRadius;
                GameObject wave = Instantiate(lightningWavePrefab, spawnPos, Quaternion.identity);
                if (wave.TryGetComponent(out SpellInterface spell))
                {
                    spell.OnCasting(dir, finalDamage * 0.45f, this.transform, element);
                }
            }
        }
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}