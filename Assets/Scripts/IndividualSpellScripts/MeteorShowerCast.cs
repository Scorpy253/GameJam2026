using UnityEngine;

public class MeteorShowerCast : MonoBehaviour, SpellInterface
{
    public GameObject meteorChildPrefab;
    public Vector2 fallDurationRange = new Vector2(1f, 9f);
    private float meteorDamage;
    private int remainingMeteors = 20;
    private float dropTimer;
    private Vector2 centerPoint;
    private SpellsList.Element elem;

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        meteorDamage = finalDamage * 0.6f;
        transform.rotation = Quaternion.identity;
        Transform nearest = SpellHelper.FindNearestEnemy(caster.position, 29f, LayerMask.GetMask("Enemies"));
        centerPoint = nearest != null ? (Vector2)nearest.position : (Vector2)caster.position + ((Vector2)aimDir).normalized * 4f;
        elem = element;
    }

    void Update()
    {
        dropTimer -= Time.deltaTime;
        if (dropTimer <= 0f && remainingMeteors > 0)
        {
            dropTimer = 0.5f;
            remainingMeteors--;

            Vector2 impactPos = centerPoint + Random.insideUnitCircle * 3.5f;
            Vector2 spawnPos = GetOffscreenSpawnPos(impactPos);
            float randomFallDuration = Random.Range(fallDurationRange.x, fallDurationRange.y);

            GameObject meteor = Instantiate(meteorChildPrefab, spawnPos, Quaternion.identity);
            meteor.GetComponent<MeteorChild>().Init(meteorDamage, elem, impactPos, randomFallDuration);
        }

        if (remainingMeteors <= 0)
        {
            Destroy(gameObject);
        }
    }
    private Vector2 GetOffscreenSpawnPos(Vector2 targetPos)
    {
        Camera cam = Camera.main;
        float topY = cam != null
            ? cam.ViewportToWorldPoint(new Vector3(0.5f, 1f, 0f)).y + 2f
            : targetPos.y + 10f;

        float spawnY = Mathf.Max(topY, targetPos.y + 8f);
        float spawnX = targetPos.x + Random.Range(-3f, -1.5f);
        return new Vector2(spawnX, spawnY);
    }
}