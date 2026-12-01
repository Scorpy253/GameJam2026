using UnityEngine;

public class WindArena : ArenaBase
{
    public static Vector2 CurrentWindVelocity { get; private set; }

    protected override SpellsList.Element ArenaElement => SpellsList.Element.Wind;

    private const float InitialSpawnDelay = 3f;
    private const float GustDuration = 6f;
    private const float CalmDuration = 3f;
    private const float WindPushSpeed = 0.55f;
    [SerializeField] private float particleSpeed = 22f;
    [SerializeField] private ParticleSystem windParticles;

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
        isGusting = false;
        phaseTimer = InitialSpawnDelay;
        CurrentWindVelocity = Vector2.zero;

        if (windParticles != null)
            windParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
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

        if (windParticles != null)
        {
            var vel = windParticles.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = dir.x * particleSpeed;
            vel.y = dir.y * particleSpeed;
            vel.z = 0f;

            windParticles.Play();
        }
    }

    private void StartCalm()
    {
        isGusting = false;
        phaseTimer = CalmDuration;
        CurrentWindVelocity = Vector2.zero;

        if (windParticles != null)
            windParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    public override void OnArenaExit()
    {
        CurrentWindVelocity = Vector2.zero;
        if (windParticles != null)
            windParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        base.OnArenaExit();
    }
}