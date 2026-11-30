using UnityEngine;

public class WaterArena : ArenaBase
{
    protected override SpellsList.Element ArenaElement => SpellsList.Element.Water;
    [SerializeField]
    private Vector2[] pitPositions = new Vector2[]
    {
        // Row 1 (Top)
        new Vector2(-5.69f, -2.45f),
        new Vector2(-4.59f, -2.13f),
        new Vector2(-9.610191f,  1.446549f),
        new Vector2( -9.235245f, 2.271433f),

        // Row 2 (Upper-Mid)
        new Vector2(0.1946783f, -0.8218817f),
        new Vector2(1.075804f,  0.07799166f),
        new Vector2( 2.03f,  0.21f),
        new Vector2(3.18f,  0.25f),

        // Row 3 (Lower-Mid)
        new Vector2(-4.098467f,0.9591177f),
        new Vector2(-2.99f,1.03f),
        new Vector2( -5.71f, 2.76f),
        new Vector2( -4.923351f, 3.490011f),

        // Row 4 (Bottom)
        new Vector2(-6.048193f, 3.658738f),
        new Vector2(-4.49f, 4.16f),
        new Vector2( 6.31f,3.36f),
        new Vector2( 7.09f, 3.36f),

        new Vector2(2.82f,-5.225655f),
        new Vector2( 3.72f,-5.48f),
        new Vector2( 4.82f, -5.44f)
    };

    private GameObject pitPrefab;

    public override void OnArenaEnter()
    {
        base.OnArenaEnter();
        pitPrefab = Resources.Load<GameObject>("ArenaHazards/WaterPit");
        SpawnPits();
    }

    private void SpawnPits()
    {
        if (pitPrefab == null || pitPositions == null) return;

        int pitLayer = LayerMask.NameToLayer("Pit");
        Transform parent = transform.parent != null ? transform.parent : transform;

        for (int i = 0; i < pitPositions.Length; i++)
        {
            GameObject pit = RegisterSpawned(Instantiate(pitPrefab, parent, false));
            pit.transform.localPosition = pitPositions[i];
            pit.transform.localRotation = Quaternion.identity;
            if (pitLayer >= 0)
                pit.layer = pitLayer;
        }
    }
}