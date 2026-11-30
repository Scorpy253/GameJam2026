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
    [SerializeField] private float launchOffsetY = 18f;
    [SerializeField] private float launchDuration = 0.12f;
    [SerializeField] private float hangTime = 1.25f;
    [SerializeField] private float slamSpeed = 65f;
    [Header("Impact & Prefab Animator")]
    [SerializeField] private float impactRadius = 2.6f;
    [SerializeField] private float knockbackForce = 9f;
    [SerializeField] private string impactAnimTrigger = "Impact";
    private static Sprite cachedCircleSprite;
    private Animator prefabAnimator;
    private SpriteRenderer prefabRenderer;
    private PlayerInputs cachedPlayerInputs;
    private Collider2D[] cachedColliders;
    private float cachedDamage;
    private SpellsList.Element cachedElement;
    private Vector3 targetLandingPos;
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
        audio = GetComponent<AudioSource>();
        cachedDamage = finalDamage;
        cachedElement = element;
        cachedPlayerInputs = caster.GetComponent<PlayerInputs>();
        cachedColliders = caster.GetComponentsInChildren<Collider2D>();
        prefabAnimator = GetComponent<Animator>();
        prefabRenderer = GetComponent<SpriteRenderer>();
        if (prefabRenderer != null) prefabRenderer.enabled = false;
        if (prefabAnimator != null) prefabAnimator.enabled = false;
        StartCoroutine(MeteorSequence(caster));
    }
    private IEnumerator MeteorSequence(Transform caster)
    {
        Vector3 startGroundPos = caster.position;
        GameObject dotObj = CreateOrSpawnRedDot(startGroundPos);
        ActiveTargetDot = dotObj.transform;
        Rigidbody2D rb = caster.GetComponent<Rigidbody2D>();
        SetCollidersEnabled(cachedColliders, false);
        if (rb != null) rb.linearVelocity = Vector2.zero;
        float elapsed = 0f;
        Vector3 skyStart = startGroundPos + Vector3.up * launchOffsetY;
        while (elapsed < launchDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / launchDuration);
            caster.position = Vector3.Lerp(startGroundPos, skyStart, t);
            transform.position = dotObj.transform.position;
            yield return null;
        }
        float airTimer = hangTime;
        while (airTimer > 0f)
        {
            airTimer -= Time.deltaTime;
            if (cachedPlayerInputs != null)
            {
                Vector2 move = cachedPlayerInputs.CurrentMoveInput;
                float speed = cachedPlayerInputs.CurrentMoveSpeed;
                dotObj.transform.position += (Vector3)(move * speed + WindArena.CurrentWindVelocity) * Time.deltaTime;
            }
            transform.position = dotObj.transform.position;
            caster.position = dotObj.transform.position + Vector3.up * launchOffsetY;
            yield return null;
        }
        if (cachedPlayerInputs != null)
            cachedPlayerInputs.MovementLocked = true;
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
        targetLandingPos = dotObj.transform.position;
        transform.position = targetLandingPos;
        caster.position = targetLandingPos + Vector3.up * launchOffsetY;
        while (Vector3.Distance(caster.position, targetLandingPos) > 0.05f)
        {
            caster.position = Vector3.MoveTowards(caster.position, targetLandingPos, slamSpeed * Time.deltaTime);
            yield return null;
        }
        caster.position = targetLandingPos;
        ActiveTargetDot = null;
        Destroy(dotObj);
        if (prefabRenderer != null) prefabRenderer.enabled = true;
        if (prefabAnimator != null)
        {
            prefabAnimator.enabled = true;
            if (!string.IsNullOrEmpty(impactAnimTrigger))
                prefabAnimator.SetTrigger(impactAnimTrigger);
        }
    }
    public void DealDamage()
    {
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, impactRadius, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null && enemies[i].TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(cachedDamage*1000, cachedElement);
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
        SetCollidersEnabled(cachedColliders, true);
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
    private static void SetCollidersEnabled(Collider2D[] cols, bool enabled)
    {
        if (cols == null) return;
        for (int i = 0; i < cols.Length; i++)
        {
            if (cols[i] != null) cols[i].enabled = enabled;
        }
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