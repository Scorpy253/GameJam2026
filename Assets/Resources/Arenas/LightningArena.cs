using UnityEngine;

public class LightningArena : ArenaBase
{
    protected override SpellsList.Element ArenaElement => SpellsList.Element.Lightning;

    private const float StrikeInterval = 3.5f;
    private const float SafePlayerRadius = 1.8f;

    private float strikeTimer;
    private GameObject boltVisualPrefab;
    private Transform playerRef;

    public override void OnArenaEnter()
    {
        base.OnArenaEnter();
        boltVisualPrefab = Resources.Load<GameObject>("ArenaHazards/ArenaLightningBolt");
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerRef = playerObj.transform;
        strikeTimer = 2f;
    }

    protected override void Update()
    {
        base.Update();

        strikeTimer -= Time.deltaTime;
        if (strikeTimer <= 0f)
        {
            strikeTimer = StrikeInterval;
            SpawnLightningVolley();
        }
    }

    private void SpawnLightningVolley()
    {
        if (boltVisualPrefab == null) return;

        int boltCount = Random.Range(1, 4);
        for (int i = 0; i < boltCount; i++)
        {
            Vector2 pos = GetValidStrikePoint();
            RegisterSpawned(Instantiate(boltVisualPrefab, pos, Quaternion.identity));
        }
    }

    private Vector2 GetValidStrikePoint()
    {
        for (int attempt = 0; attempt < 10; attempt++)
        {
            Vector2 candidate = GetRandomArenaPoint();
            if (playerRef == null || Vector2.Distance(candidate, playerRef.position) >= SafePlayerRadius)
                return candidate;
        }
        return GetRandomArenaPoint();
    }
}