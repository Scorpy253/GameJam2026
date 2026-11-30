using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance { get; private set; }

    [Header("UI Reference")]
    [SerializeField] private TMP_Text timerText;

    public float ElapsedTime { get; private set; }
    private bool isRunning = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ElapsedTime = 0f;
        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (!isRunning) return;

        ElapsedTime += Time.deltaTime;
        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(ElapsedTime / 60f);
        int seconds = Mathf.FloorToInt(ElapsedTime % 60f);
        timerText.text = $"{minutes}:{seconds:00}";
    }

    public void StopTimer() => isRunning = false;
    public void ResumeTimer() => isRunning = true;
    public void ResetTimer()
    {
        ElapsedTime = 0f;
        UpdateTimerDisplay();
    }

    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(ElapsedTime / 60f);
        int seconds = Mathf.FloorToInt(ElapsedTime % 60f);
        return $"{minutes}:{seconds:00}";
    }
}