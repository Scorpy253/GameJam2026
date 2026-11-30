using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
public class TormentPulseCast : MonoBehaviour, SpellInterface
{
    private float damage;
    private Transform casterRef;
    private SpellsList.Element elem;
    private const float PulseRadius = 2.5f;
    private const float Duration = 10f;
    private const float TickInterval = 2f;
    private const float ZapVisibleDuration = 0.5f;
    private static readonly Color LightColor = new Color(0.17f, 0.55f, 1f, 1f);
    private static readonly Color CoreColor = new Color(0.5f, 1.5f, 2.5f, 1f);
    private static readonly Color GlowColor = new Color(0.1f, 0.45f, 1f, 0.35f);
    private const float BaseLightIntensity = 1.2f;
    private const float LightOuterRadius = 2.5f;
    private const int ArcSegments = 12;
    private const float ArcHeight = 0.65f;
    private float durationTimer;
    private float tickTimer;
    private float zapVisualTimer;
    private int buffId = -1;
    private Light2D playerLight;
    private Material lineMaterial;
    private AudioSource audio;
    private struct TetherPair
    {
        public LineRenderer core;
        public LineRenderer glow;
    }
    private readonly List<TetherPair> tetherPool = new List<TetherPair>();
    private readonly List<Transform> zappedTargets = new List<Transform>();
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        casterRef = caster;
        transform.rotation = Quaternion.identity;
        transform.position = caster.position;
        elem = element;
        durationTimer = Duration;
        tickTimer = 0f;
        zapVisualTimer = 0f;
        Sprite icon = Resources.Load<Sprite>("SpellIcons/TormentPulse");
        if (icon == null)
            icon = Resources.Load<Sprite>("SpellIcons/Torment Pulse");
        buffId = CastInputUI.RegisterBuff(icon, Duration);
        SetupLight();
        audio = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if (casterRef == null)
        {
            DestroyMe();
            return;
        }
        transform.position = casterRef.position;
        if (playerLight != null)
        {
            playerLight.intensity = BaseLightIntensity + Mathf.Sin(Time.time * 10f) * 0.4f;
        }
        tickTimer -= Time.deltaTime;
        if (tickTimer <= 0f)
        {
            tickTimer = TickInterval;
            DealDamage();
        }
        if (zapVisualTimer > 0f)
        {
            zapVisualTimer -= Time.deltaTime;
            UpdateTethers();
            if (zapVisualTimer <= 0f)
            {
                HideAllTethers();
            }
        }
        durationTimer -= Time.deltaTime;
        CastInputUI.UpdateBuff(buffId, durationTimer);
        if (durationTimer <= 0f)
        {
            DestroyMe();
        }
    }
    public void DealDamage()
    {
        zappedTargets.Clear();
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, PulseRadius, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null && enemies[i].TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(damage, elem);
                zappedTargets.Add(enemies[i]);
            }
        }
        if (zappedTargets.Count > 0)
        {
            zapVisualTimer = ZapVisibleDuration;
            UpdateTethers();
        }
        else
        {
            HideAllTethers();
        }
        audio.Play();
    }
    private void SetupLight()
    {
        playerLight = GetComponentInChildren<Light2D>();
        if (playerLight == null)
        {
            GameObject lightObj = new GameObject("TormentLight");
            lightObj.transform.SetParent(transform, false);
            playerLight = lightObj.AddComponent<Light2D>();
            playerLight.lightType = Light2D.LightType.Point;
        }
        playerLight.color = LightColor;
        playerLight.intensity = BaseLightIntensity;
        playerLight.pointLightInnerRadius = 0.5f;
        playerLight.pointLightOuterRadius = LightOuterRadius;
        playerLight.falloffIntensity = 0.6f;
    }
    private void HideAllTethers()
    {
        for (int i = 0; i < tetherPool.Count; i++)
        {
            tetherPool[i].core.gameObject.SetActive(false);
            tetherPool[i].glow.gameObject.SetActive(false);
        }
    }
    private void UpdateTethers()
    {
        while (tetherPool.Count < zappedTargets.Count)
        {
            tetherPool.Add(CreateTetherPair());
        }
        Vector3 start = transform.position;
        for (int i = 0; i < tetherPool.Count; i++)
        {
            bool active = i < zappedTargets.Count && zappedTargets[i] != null && zappedTargets[i].gameObject.activeInHierarchy;
            tetherPool[i].core.gameObject.SetActive(active);
            tetherPool[i].glow.gameObject.SetActive(active);
            if (!active) continue;
            Vector3 end = zappedTargets[i].position;
            Vector3 mid = (start + end) * 0.5f;
            float wave = Mathf.Sin(Time.time * 12f + i * 1.7f) * 0.15f;
            Vector3 control = mid + Vector3.up * (ArcHeight + wave);
            for (int s = 0; s < ArcSegments; s++)
            {
                float t = s / (float)(ArcSegments - 1);
                float u = 1f - t;
                Vector3 pt = (u * u * start) + (2f * u * t * control) + (t * t * end);
                if (s > 0 && s < ArcSegments - 1)
                {
                    float jitter = Mathf.Sin(Time.time * 35f + s * 2.3f + i) * 0.04f;
                    pt.y += jitter;
                }
                tetherPool[i].core.SetPosition(s, pt);
                tetherPool[i].glow.SetPosition(s, pt);
            }
        }
    }
    private TetherPair CreateTetherPair()
    {
        if (lineMaterial == null)
            lineMaterial = new Material(Shader.Find("Sprites/Default"));
        return new TetherPair
        {
            glow = BuildLine("TormentTetherGlow", GlowColor, 0.24f, 0.12f, 9),
            core = BuildLine("TormentTetherCore", CoreColor, 0.06f, 0.03f, 10)
        };
    }
    private LineRenderer BuildLine(string objName, Color color, float startW, float endW, int sortingOrder)
    {
        GameObject obj = new GameObject(objName);
        obj.transform.SetParent(transform, false);
        LineRenderer lr = obj.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.positionCount = ArcSegments;
        lr.material = lineMaterial;
        lr.startColor = color;
        lr.endColor = color;
        lr.startWidth = startW;
        lr.endWidth = endW;
        lr.numCapVertices = 4;
        lr.sortingOrder = sortingOrder;
        return lr;
    }
    private void OnDestroy()
    {
        if (buffId >= 0)
            CastInputUI.UpdateBuff(buffId, 0f);
        if (lineMaterial != null)
            Destroy(lineMaterial);
    }
    private void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}