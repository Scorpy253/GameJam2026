using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;

public class MenuAnimationManager : MonoBehaviour
{
    public static MenuAnimationManager instance;
    public CanvasGroup canvasGroup;
    public float fadeDuration = 2f;
    public RectTransform[] parallaxLayers;
    public float[] parallaxIntensities;
    public float smoothness = 5f;
    private bool isTransitioning = false;
    private Vector2[] initialPositions;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(instance.gameObject);
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        CacheParallaxPositions();
    }

    void Update()
    {
        if (!isTransitioning)
            ApplyParallax();
    }

    public void CacheParallaxPositions()
    {
        if (parallaxLayers != null && parallaxLayers.Length > 0)
        {
            initialPositions = new Vector2[parallaxLayers.Length];
            for (int i = 0; i < parallaxLayers.Length; i++)
            {
                if (parallaxLayers[i] != null)
                    initialPositions[i] = parallaxLayers[i].anchoredPosition;
            }
        }
        else
        {
            initialPositions = null;
        }
    }

    void ApplyParallax()
    {
        if (parallaxLayers == null || initialPositions == null || Mouse.current == null)
            return;

        Vector2 rawMouse = Mouse.current.position.ReadValue();
        Vector2 mousePos = new Vector2(
            (rawMouse.x / Screen.width) - 0.5f,
            (rawMouse.y / Screen.height) - 0.5f
        );

        int count = Mathf.Min(parallaxLayers.Length, initialPositions.Length);
        for (int i = 0; i < count; i++)
        {
            if (parallaxLayers[i] == null) continue;

            float intensity = (parallaxIntensities != null && i < parallaxIntensities.Length) ? parallaxIntensities[i] : 15f;
            Vector2 targetPosition = initialPositions[i] + (mousePos * intensity);
            parallaxLayers[i].anchoredPosition = Vector2.Lerp(
                parallaxLayers[i].anchoredPosition,
                targetPosition,
                Time.unscaledDeltaTime * smoothness
            );
        }
    }

    public void FadeToScene(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(FadeRoutine(sceneName));
    }

    public void ExitGame()
    {
        if (isTransitioning) return;
        StartCoroutine(ExitRoutine());
    }

    IEnumerator ExitRoutine()
    {
        isTransitioning = true;
        SaveCurrentGame();

        if (canvasGroup != null)
            canvasGroup.blocksRaycasts = true;

        if (MusicManager.Instance != null)
            MusicManager.Instance.FadeOutMusic(fadeDuration);

        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            if (canvasGroup != null)
                canvasGroup.alpha = Mathf.Clamp01(timer / fadeDuration);
            yield return null;
        }

        if (canvasGroup != null)
            canvasGroup.alpha = 1f;

        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SaveCurrentGame()
    {
        PlayerInformation playerInfo = FindAnyObjectByType<PlayerInformation>();
        if (playerInfo != null)
        {
            SaveData data = SaveSystem.Load() ?? new SaveData();
            data.totalGold = playerInfo.totalGold;
            data.Firecoin = playerInfo.Firecoin;
            data.Watercoin = playerInfo.Watercoin;
            data.Earthcoin = playerInfo.Earthcoin;
            data.Windcoin = playerInfo.Windcoin;
            data.Lightcoin = playerInfo.Lightcoin;
            SaveSystem.Save(data);
        }
    }

    IEnumerator FadeRoutine(string sceneName)
    {
        isTransitioning = true;
        canvasGroup.blocksRaycasts = true;

        if (MusicManager.Instance != null)
            MusicManager.Instance.FadeOutMusic(fadeDuration);

        // Future feature to make start camera zoom-in here alongside the screen and audio fade-out

        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Clamp01(timer / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 1f;
        parallaxLayers = null;
        initialPositions = null;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        while (!operation.isDone)
            yield return null;

        timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(timer / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        isTransitioning = false;
    }
}