using UnityEngine;

public class WindArena : ArenaBase
{
    public static Vector2 CurrentWindVelocity { get; private set; }

    protected override SpellsList.Element ArenaElement => SpellsList.Element.Wind;

    private const float GustDuration = 6f;
    private const float CalmDuration = 3f;
    private const float WindPushSpeed = 0.55f;

    private static readonly Vector2[] CardinalDirections =
    {
        Vector2.up,
        Vector2.down,
        Vector2.left,
        Vector2.right
    };

    private float phaseTimer;
    private bool isGusting;

    public override void OnArenaEnter()
    {
        base.OnArenaEnter();
        StartGust();
    }

    protected override void Update()
    {
        base.Update();

        phaseTimer -= Time.deltaTime;
        if (phaseTimer <= 0f)
        {
            if (isGusting)
                StartCalm();
            else
                StartGust();
        }
    }

    private void StartGust()
    {
        isGusting = true;
        phaseTimer = GustDuration;
        Vector2 dir = CardinalDirections[Random.Range(0, CardinalDirections.Length)];
        CurrentWindVelocity = dir * WindPushSpeed;
    }

    private void StartCalm()
    {
        isGusting = false;
        phaseTimer = CalmDuration;
        CurrentWindVelocity = Vector2.zero;
    }

    public override void OnArenaExit()
    {
        CurrentWindVelocity = Vector2.zero;
        base.OnArenaExit();
    }
}