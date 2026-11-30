using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }
    public static bool IsPaused { get; private set; }

    [Header("Menu & Scene Settings")]
    [SerializeField] private Animator pauseMenuAnimator;
    [SerializeField] private PlayerInformation playerInfo;
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string openTrigger = "Open";
    [SerializeField] private string closeTrigger = "Close";

    [Header("Screen Dimmer for no inputs")]
    [SerializeField] private CanvasGroup backdropDimmer;
    [Range(0f, 1f)]
    [SerializeField] private float dimmedAlpha = 0.65f;
    [SerializeField] private float dimFadeDuration = 0.2f;

    private Coroutine dimRoutine;
    private bool isExiting;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        IsPaused = false;
        isExiting = false;
        Time.timeScale = 1f;

        if (pauseMenuAnimator == null)
            pauseMenuAnimator = GetComponent<Animator>();

        if (pauseMenuAnimator != null)
            pauseMenuAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            IsPaused = false;
            Time.timeScale = 1f;
        }
    }

    public static void TogglePause()
    {
        if (Instance == null || Instance.isExiting) return;

        if (IsPaused)
            Resume();
        else
            Pause();
    }

    public static void Pause()
    {
        if (Instance == null || IsPaused || Instance.isExiting) return;

        IsPaused = true;
        Time.timeScale = 0f;

        if (Instance.pauseMenuAnimator != null && !string.IsNullOrEmpty(Instance.openTrigger))
            Instance.pauseMenuAnimator.SetTrigger(Instance.openTrigger);

        Instance.ShowBackdropDimmer();
    }

    public static void Resume()
    {
        if (Instance == null || !IsPaused || Instance.isExiting) return;

        IsPaused = false;
        Time.timeScale = 1f;

        if (Instance.pauseMenuAnimator != null && !string.IsNullOrEmpty(Instance.closeTrigger))
            Instance.pauseMenuAnimator.SetTrigger(Instance.closeTrigger);

        Instance.HideBackdropDimmer();
    }

    public static void SaveAndExit()
    {
        if (Instance == null || Instance.isExiting) return;
        Instance.isExiting = true;

        if (Instance.playerInfo != null)
            Instance.playerInfo.SaveCurrentData();

        if (MenuAnimationManager.instance != null)
        {
            MenuAnimationManager.instance.FadeToScene(Instance.mainMenuSceneName);
        }
        else
        {
            IsPaused = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(Instance.mainMenuSceneName);
        }
    }
    public void OnResumeButtonClicked() => Resume();
    public void OnSaveAndExitButtonClicked() => SaveAndExit();
    public void ShowBackdropDimmer()
    {
        if (backdropDimmer == null) return;

        backdropDimmer.blocksRaycasts = true;
        backdropDimmer.interactable = true;

        if (dimRoutine != null) StopCoroutine(dimRoutine);
        dimRoutine = StartCoroutine(FadeBackdropRoutine(dimmedAlpha, true));
    }
    public void HideBackdropDimmer()
    {
        if (backdropDimmer == null) return;

        if (dimRoutine != null) StopCoroutine(dimRoutine);
        dimRoutine = StartCoroutine(FadeBackdropRoutine(0f, false));
    }
    private IEnumerator FadeBackdropRoutine(float targetAlpha, bool keepBlockingAtEnd)
    {
        float startAlpha = backdropDimmer.alpha;
        float elapsed = 0f;

        while (elapsed < dimFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            backdropDimmer.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / dimFadeDuration);
            yield return null;
        }

        backdropDimmer.alpha = targetAlpha;
        backdropDimmer.blocksRaycasts = keepBlockingAtEnd;
        backdropDimmer.interactable = keepBlockingAtEnd;
        dimRoutine = null;
    }
}