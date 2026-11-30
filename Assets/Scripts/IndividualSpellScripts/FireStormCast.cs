using UnityEngine;

public class FireStormCast : MonoBehaviour, SpellInterface
{
    public GameObject firePillarChildPrefab;
    private float pillarDamage;
    private int pillarsRemaining = 10;
    private float spawnTimer;
    private Vector2 centerPoint;
    private SpellsList.Element elem;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        pillarDamage = finalDamage * 0.24f;
        transform.rotation = Quaternion.identity;

        Transform nearest = SpellHelper.FindNearestEnemy(caster.position, 9f, LayerMask.GetMask("Enemies"));
        centerPoint = nearest != null
            ? (Vector2)nearest.position
            : (Vector2)caster.position + ((Vector2)aimDir).normalized * 4f;
        elem = element;
    }
    void Update()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f && pillarsRemaining > 0)
        {
            spawnTimer = 0.2f;
            pillarsRemaining--;

            Vector2 eruptPos = centerPoint + Random.insideUnitCircle * 3.5f;
            GameObject pillar = Instantiate(firePillarChildPrefab, eruptPos, Quaternion.identity);
            pillar.GetComponent<FirePillarChild>().Init(pillarDamage, elem);
        }
        if (pillarsRemaining <= 0)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }
}