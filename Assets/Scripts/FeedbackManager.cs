using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FeedbackManager : MonoBehaviour
{
    private static FeedbackManager runner;

    [Header("Optional Scene Overrides")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Volume globalVolume;

    private Vector3 lastShakeOffset;
    private Vignette vignette;
    private ChromaticAberration chromaticAberration;
    private Coroutine shakeRoutine;
    private Coroutine filterRoutine;
    private Coroutine overlayRoutine;
    private Coroutine hitstopRoutine;
    private bool isInitialized;

    private static FeedbackManager Runner
    {
        get
        {
            if (runner == null)
            {
                runner = FindAnyObjectByType<FeedbackManager>();
                if (runner == null)
                {
                    var go = new GameObject("[FeedbackManager]");
                    runner = go.AddComponent<FeedbackManager>();
                }
                runner.Initialize();
            }
            return runner;
        }
    }

    private void Awake()
    {
        if (runner != null && runner != this)
        {
            Destroy(gameObject);
            return;
        }
        runner = this;
        Initialize();
    }

    private void Initialize()
    {
        if (isInitialized) return;
        isInitialized = true;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (globalVolume == null)
            globalVolume = FindAnyObjectByType<Volume>();

        if (globalVolume != null && globalVolume.profile != null)
        {
            globalVolume.profile.TryGet(out vignette);
            globalVolume.profile.TryGet(out chromaticAberration);
        }
    }

    public static void Shake(float force, float duration)
    {
        var r = Runner;
        if (r.cameraTransform == null) return;

        if (r.shakeRoutine != null)
        {
            r.StopCoroutine(r.shakeRoutine);
            r.cameraTransform.localPosition -= r.lastShakeOffset;
            r.lastShakeOffset = Vector3.zero;
        }
        r.shakeRoutine = r.StartCoroutine(r.ShakeCoroutine(force, duration));
    }

    public static void PulseFilter(Color color, float vignetteIntensity, float chromaticIntensity, float duration)
    {
        var r = Runner;
        if (r.filterRoutine != null) r.StopCoroutine(r.filterRoutine);
        r.filterRoutine = r.StartCoroutine(r.FilterCoroutine(color, vignetteIntensity, chromaticIntensity, duration));
    }

    public static void Overlay(Color color, float vignetteIntensity, float chromaticIntensity, float duration, float fadeInTime = 0.25f, float fadeOutTime = 0.4f)
    {
        var r = Runner;
        if (r.overlayRoutine != null) r.StopCoroutine(r.overlayRoutine);
        r.overlayRoutine = r.StartCoroutine(r.OverlayCoroutine(color, vignetteIntensity, chromaticIntensity, duration, fadeInTime, fadeOutTime));
    }

    public static void StopOverlay(float fadeOutTime = 0.25f)
    {
        var r = Runner;
        if (r.overlayRoutine != null) r.StopCoroutine(r.overlayRoutine);
        r.overlayRoutine = r.StartCoroutine(r.FadeOutOverlayCoroutine(fadeOutTime));
    }

    public static void Hitstop(float duration, float timeScale = 0.05f)
    {
        var r = Runner;
        if (r.hitstopRoutine != null) r.StopCoroutine(r.hitstopRoutine);
        r.hitstopRoutine = r.StartCoroutine(r.HitstopCoroutine(duration, timeScale));
    }

    public static void Impact(float shakeForce, float shakeDuration, Color flashColor, float vignetteIntensity = 0.35f, float chromaticIntensity = 0.4f, float filterDuration = 0.25f, float hitstopDuration = 0f)
    {
        if (shakeForce > 0f && shakeDuration > 0f)
            Shake(shakeForce, shakeDuration);
        if (filterDuration > 0f && (vignetteIntensity > 0f || chromaticIntensity > 0f))
            PulseFilter(flashColor, vignetteIntensity, chromaticIntensity, filterDuration);
        if (hitstopDuration > 0f)
            Hitstop(hitstopDuration);
    }

    private IEnumerator ShakeCoroutine(float force, float duration)
    {
        float elapsed = 0f;
        lastShakeOffset = Vector3.zero;

        while (elapsed < duration)
        {
            if (cameraTransform == null) yield break;

            cameraTransform.localPosition -= lastShakeOffset;

            float damper = 1f - (elapsed / duration);
            Vector2 offset = Random.insideUnitCircle * (force * damper);
            lastShakeOffset = new Vector3(offset.x, offset.y, 0f);
            cameraTransform.localPosition += lastShakeOffset;

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        if (cameraTransform != null)
            cameraTransform.localPosition -= lastShakeOffset;

        lastShakeOffset = Vector3.zero;
        shakeRoutine = null;
    }

    private IEnumerator FilterCoroutine(Color flashColor, float targetVignette, float targetChromatic, float duration)
    {
        SetFilterState(flashColor);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = 1f - (elapsed / duration);
            if (vignette != null) vignette.intensity.value = targetVignette * t;
            if (chromaticAberration != null) chromaticAberration.intensity.value = targetChromatic * t;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        ResetFilterState();
        filterRoutine = null;
    }

    private IEnumerator OverlayCoroutine(Color overlayColor, float targetVignette, float targetChromatic, float duration, float fadeInTime, float fadeOutTime)
    {
        SetFilterState(overlayColor);

        float elapsed = 0f;
        while (elapsed < fadeInTime)
        {
            float t = fadeInTime > 0f ? (elapsed / fadeInTime) : 1f;
            if (vignette != null) vignette.intensity.value = targetVignette * t;
            if (chromaticAberration != null) chromaticAberration.intensity.value = targetChromatic * t;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        if (vignette != null) vignette.intensity.value = targetVignette;
        if (chromaticAberration != null) chromaticAberration.intensity.value = targetChromatic;

        float holdDuration = Mathf.Max(0f, duration - fadeInTime - fadeOutTime);
        if (holdDuration > 0f)
            yield return new WaitForSecondsRealtime(holdDuration);

        elapsed = 0f;
        while (elapsed < fadeOutTime)
        {
            float t = fadeOutTime > 0f ? 1f - (elapsed / fadeOutTime) : 0f;
            if (vignette != null) vignette.intensity.value = targetVignette * t;
            if (chromaticAberration != null) chromaticAberration.intensity.value = targetChromatic * t;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        ResetFilterState();
        filterRoutine = null;
    }

    private IEnumerator FadeOutOverlayCoroutine(float fadeOutTime)
    {
        float startVignette = vignette != null ? vignette.intensity.value : 0f;
        float startChromatic = chromaticAberration != null ? chromaticAberration.intensity.value : 0f;

        float elapsed = 0f;
        while (elapsed < fadeOutTime)
        {
            float t = fadeOutTime > 0f ? 1f - (elapsed / fadeOutTime) : 0f;
            if (vignette != null) vignette.intensity.value = startVignette * t;
            if (chromaticAberration != null) chromaticAberration.intensity.value = startChromatic * t;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        ResetFilterState();
        filterRoutine = null;
    }

    private void SetFilterState(Color color)
    {
        if (vignette != null)
        {
            vignette.active = true;
            vignette.color.overrideState = true;
            vignette.intensity.overrideState = true;
            vignette.smoothness.overrideState = true;
            vignette.color.value = color;
            vignette.smoothness.value = 0.65f;
        }
        if (chromaticAberration != null)
        {
            chromaticAberration.active = true;
            chromaticAberration.intensity.overrideState = true;
        }
    }

    private void ResetFilterState()
    {
        if (vignette != null) vignette.intensity.value = 0f;
        if (chromaticAberration != null) chromaticAberration.intensity.value = 0f;
    }

    private IEnumerator HitstopCoroutine(float duration, float timeScale)
    {
        Time.timeScale = timeScale;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
        hitstopRoutine = null;
    }
}