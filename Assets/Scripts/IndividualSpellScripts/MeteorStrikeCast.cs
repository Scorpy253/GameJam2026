using System.Collections;
using UnityEngine;

public class MeteorStrikeCast : MonoBehaviour, SpellInterface
{
    public static Transform ActiveTargetDot { get; private set; }
    [Header("Red Target Dot")]
    [SerializeField] private GameObject redDotPrefab;
    [SerializeField] private Color fallbackDotColor = new Color(1f, 0.15f, 0.15f, 0.85f);
    [SerializeField] private float dotRadius = 0.6f;
    [Header("Timing & Speed")]
    [SerializeField] private float launchDuration = 0.12f;
    [SerializeField] private float hangTime = 1.25f;
    [SerializeField] private float slamDuration = 0.25f;
    [Header("Impact & Prefab Animator")]
    private float impactRadius = 2.6f;
    private float knockbackForce = 9f;
    private string impactAnimTrigger = "Impact";

    private static Sprite cachedCircleSprite;
    private Animator prefabAnimator;
    private SpriteRenderer prefabRenderer;
    private SpriteRenderer casterRenderer;
    private PlayerInputs cachedPlayerInputs;
    private int playerLayer;
    private int enemyLayer;
    private int enemyProjLayer;
    private float cachedDamage;
    private SpellsList.Element cachedElement;
    private bool controlsRestored;
    private AudioSource audio;

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        if (caster == null)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
            return;
        }
        transform.rotation = Quaternion.identity;
        audio = GetComponent<AudioSource>();
        cachedDamage = finalDamage;
        cachedElement = element;
        cachedPlayerInputs = caster.GetComponent<PlayerInputs>();
        casterRenderer = caster.GetComponent<SpriteRenderer>();
        playerLayer = caster.gameObject.layer;
        enemyLayer = LayerMask.NameToLayer("Enemies");
        enemyProjLayer = LayerMask.NameToLayer("EnemyProjectiles");
        prefabAnimator = GetComponent<Animator>();
        prefabRenderer = GetComponent<SpriteRenderer>();
        if (prefabRenderer != null) prefabRenderer.enabled = false;
        if (prefabAnimator != null) prefabAnimator.enabled = false;
        StartCoroutine(MeteorSequence(caster));
    }

    private IEnumerator MeteorSequence(Transform caster)
    {
        GameObject dotObj = CreateOrSpawnRedDot(caster.position);
        ActiveTargetDot = dotObj.transform;

        if (casterRenderer != null) casterRenderer.enabled = false;
        SetEnemyCollisionIgnored(true);

        float elapsed = 0f;
        while (elapsed < launchDuration)
        {
            elapsed += Time.deltaTime;
            dotObj.transform.position = caster.position;
            transform.position = caster.position;
            yield return null;
        }

        float airTimer = hangTime;
        while (airTimer > 0f)
        {
            airTimer -= Time.deltaTime;
            dotObj.transform.position = caster.position;
            transform.position = caster.position;
            yield return null;
        }

        if (cachedPlayerInputs != null)
            cachedPlayerInputs.MovementLocked = true;
        Rigidbody2D rb = caster.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        transform.position = caster.position;

        if (slamDuration > 0f)
            yield return new WaitForSeconds(slamDuration);

        if (casterRenderer != null) casterRenderer.enabled = true;
        SetEnemyCollisionIgnored(false);

        ActiveTargetDot = null;
        Destroy(dotObj);

        if (prefabRenderer != null) prefabRenderer.enabled = true;
        if (prefabAnimator != null)
        {
            prefabAnimator.enabled = true;
            prefabAnimator.Update(0f);
            if (!string.IsNullOrEmpty(impactAnimTrigger))
                prefabAnimator.SetTrigger(impactAnimTrigger);
        }
    }

    private void SetEnemyCollisionIgnored(bool ignore)
    {
        if (enemyLayer >= 0)
            Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, ignore);
        if (enemyProjLayer >= 0)
            Physics2D.IgnoreLayerCollision(playerLayer, enemyProjLayer, ignore);
    }

    public void DealDamage()
    {
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, impactRadius, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null && enemies[i].TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(cachedDamage * 1000, cachedElement);
                Vector2 pushDir = ((Vector2)enemies[i].position - (Vector2)transform.position).normalized;
                if (pushDir.sqrMagnitude < 0.01f) pushDir = Vector2.up;
                ai.ApplyKnockback(pushDir, knockbackForce, 0.25f);
            }
        }
    }

    public void PlayEffect()
    {
        audio.Play();
    }

    public void DestroyMe()
    {
        RestorePlayerState();
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }

    private void RestorePlayerState()
    {
        if (controlsRestored) return;
        controlsRestored = true;
        SetEnemyCollisionIgnored(false);
        if (casterRenderer != null)
            casterRenderer.enabled = true;
        if (cachedPlayerInputs != null)
            cachedPlayerInputs.MovementLocked = false;
    }

    private GameObject CreateOrSpawnRedDot(Vector3 position)
    {
        if (redDotPrefab != null)
            return Instantiate(redDotPrefab, position, Quaternion.identity);
        GameObject dot = new GameObject("MeteorTargetDot");
        dot.transform.position = position;
        dot.transform.localScale = Vector3.one * (dotRadius * 2f);
        SpriteRenderer sr = dot.AddComponent<SpriteRenderer>();
        sr.sprite = GetCircleSprite();
        sr.color = fallbackDotColor;
        sr.sortingOrder = 5;
        return dot;
    }

    private static Sprite GetCircleSprite()
    {
        if (cachedCircleSprite != null) return cachedCircleSprite;
        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = (size - 1) * 0.5f;
        float rSq = center * center;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                tex.SetPixel(x, y, (dx * dx + dy * dy <= rSq) ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        cachedCircleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return cachedCircleSprite;
    }

    private void OnDestroy()
    {
        RestorePlayerState();
        if (ActiveTargetDot != null)
        {
            Destroy(ActiveTargetDot.gameObject);
            ActiveTargetDot = null;
        }
    }
}