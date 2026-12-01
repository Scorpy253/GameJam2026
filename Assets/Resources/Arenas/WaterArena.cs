using System.Collections;
using UnityEngine;

public class WaterArena : ArenaBase
{
    protected override SpellsList.Element ArenaElement => SpellsList.Element.Water;
    private float standThreshold = 2f;
    private float tickInterval = 0.5f;
    private int tickDamage = 5;
    private float minMoveSpeed = 0.5f;
    private Color frostWarningColor = new Color(0.45f, 0.85f, 1f, 1f);
    private Transform playerTransform;
    private PlayerInformation playerInfo;
    private SpriteRenderer[] playerRenderers;
    private Color[] originalPlayerColors;
    private Coroutine frostRoutine;
    public override void OnArenaEnter()
    {
        base.OnArenaEnter();
        ResolvePlayerReferences();

        StopFrostRoutine();
        frostRoutine = StartCoroutine(FrostbiteRoutine());
    }

    public override void OnArenaExit()
    {
        StopFrostRoutine();
        base.OnArenaExit();
    }

    private void ResolvePlayerReferences()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerInfo = playerObj.GetComponent<PlayerInformation>();
        }

        if (playerInfo == null)
        {
            playerInfo = FindAnyObjectByType<PlayerInformation>();
            if (playerInfo != null && playerTransform == null)
                playerTransform = playerInfo.transform;
        }

        if (playerTransform != null)
        {
            playerRenderers = playerTransform.GetComponentsInChildren<SpriteRenderer>(true);
            originalPlayerColors = new Color[playerRenderers.Length];
            for (int i = 0; i < playerRenderers.Length; i++)
                originalPlayerColors[i] = playerRenderers[i].color;
        }
    }

    private IEnumerator FrostbiteRoutine()
    {
        while (playerTransform == null || playerInfo == null)
        {
            ResolvePlayerReferences();
            yield return null;
        }

        Vector3 lastPos = playerTransform.position;
        float stillTimer = 0f;
        float tickTimer = 0f;

        while (playerTransform != null && playerInfo != null)
        {
            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                yield return null;
                continue;
            }

            float speed = Vector3.Distance(playerTransform.position, lastPos) / dt;
            lastPos = playerTransform.position;

            if (speed <= minMoveSpeed)
            {
                stillTimer += dt;
                float buildup = Mathf.Clamp01(stillTimer / standThreshold);
                ApplyFrostTint(buildup);

                if (stillTimer >= standThreshold)
                {
                    tickTimer += dt;
                    if (tickTimer >= tickInterval)
                    {
                        tickTimer -= tickInterval;
                        ApplyFrostDamage();
                    }
                }
            }
            else
            {
                stillTimer = 0f;
                tickTimer = 0f;
                ResetFrostTint();
            }

            yield return null;
        }
    }

    private void ApplyFrostTint(float buildup)
    {
        if (playerRenderers == null) return;
        for (int i = 0; i < playerRenderers.Length; i++)
        {
            if (playerRenderers[i] != null)
                playerRenderers[i].color = Color.Lerp(originalPlayerColors[i], frostWarningColor, buildup);
        }
    }

    private void ResetFrostTint()
    {
        if (playerRenderers == null) return;
        for (int i = 0; i < playerRenderers.Length; i++)
        {
            if (playerRenderers[i] != null)
                playerRenderers[i].color = originalPlayerColors[i];
        }
    }

    private void ApplyFrostDamage()
    {
        if (playerInfo != null)
            playerInfo.TakeDamage(tickDamage, this.transform);
    }

    private void StopFrostRoutine()
    {
        if (frostRoutine != null)
        {
            StopCoroutine(frostRoutine);
            frostRoutine = null;
        }

        ResetFrostTint();
    }

    private void OnDisable()
    {
        StopFrostRoutine();
    }
}