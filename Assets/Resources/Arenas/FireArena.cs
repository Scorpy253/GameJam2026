using UnityEngine;

public class FireArena : ArenaBase
{
    protected override SpellsList.Element ArenaElement => SpellsList.Element.Fire;

    private const float SpawnInterval = 4f;
    private const int MaxActiveHazards = 8;

    private float spawnTimer;
    private GameObject fireHazardPrefab;
    private int activeCount;

    public override void OnArenaEnter()
    {
        base.OnArenaEnter();
        fireHazardPrefab = Resources.Load<GameObject>("ArenaHazards/FireHazard");
        spawnTimer = 1.5f;
    }
    protected override void Update()
    {
        base.Update();

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            spawnTimer = SpawnInterval;
            if (activeCount < MaxActiveHazards && fireHazardPrefab != null)
            {
                Vector2 pos = GetRandomArenaPoint();
                GameObject hazard = RegisterSpawned(Instantiate(fireHazardPrefab, pos, Quaternion.identity));
                activeCount++;
                FireHazard fh = hazard.GetComponent<FireHazard>();
                if (fh == null) fh = hazard.AddComponent<FireHazard>();
                fh.Init(() => activeCount--);
            }
        }
    }
}