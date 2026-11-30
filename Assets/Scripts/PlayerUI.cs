using TMPro;
using UnityEngine;

public class PlayerHUDUI : MonoBehaviour
{
    public static PlayerHUDUI Instance { get; private set; }

    [Header("Player Reference")]
    [SerializeField] private PlayerInformation playerInfo;

    [Header("Health Bar Sprite UI")]
    [SerializeField] private RectTransform healthBarRect;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private float healthLerpSpeed = 12f;

    [Header("Currency Texts")]
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI fireShardText;
    [SerializeField] private TextMeshProUGUI waterShardText;
    [SerializeField] private TextMeshProUGUI earthShardText;
    [SerializeField] private TextMeshProUGUI windShardText;
    [SerializeField] private TextMeshProUGUI lightningShardText;

    [Header("Currency Window Animation & Timing")]
    [SerializeField] private Animator currencyAnimator;
    [SerializeField] private string showTriggerName = "Show";
    [SerializeField] private string hideTriggerName = "Hide";
    [SerializeField] private float visibleDuration = 3.5f;

    private float targetHealthScale = 1f;
    private float currentHealthScale = 1f;
    private float idleTimer;
    private bool isShowing;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ResolvePlayerInfo();
        RefreshCurrencyTexts();
    }

    private void Update()
    {
        // Smoothly scale the health bar sprite on X
        if (healthBarRect != null && !Mathf.Approximately(currentHealthScale, targetHealthScale))
        {
            currentHealthScale = Mathf.Lerp(currentHealthScale, targetHealthScale, Time.deltaTime * healthLerpSpeed);
            if (Mathf.Abs(currentHealthScale - targetHealthScale) < 0.001f)
                currentHealthScale = targetHealthScale;

            Vector3 scale = healthBarRect.localScale;
            scale.x = currentHealthScale;
            healthBarRect.localScale = scale;
        }
        if (!isShowing) return;

        idleTimer -= Time.deltaTime;
        if (idleTimer <= 0f)
        {
            isShowing = false;
            if (currencyAnimator != null)
            {
                currencyAnimator.ResetTrigger(showTriggerName);
                currencyAnimator.SetTrigger(hideTriggerName);
            }
        }
    }
    public static void UpdateHealth(float currentHp, float maxHp)
    {
        if (Instance == null) return;

        Instance.targetHealthScale = maxHp > 0f ? Mathf.Clamp01(currentHp / maxHp) : 0f;

        if (Instance.healthText != null)
            Instance.healthText.text = $"{Mathf.CeilToInt(currentHp)} / {Mathf.CeilToInt(maxHp)}";
    }

    public static void RefreshCurrency()
    {
        if (Instance == null) return;

        Instance.ResolvePlayerInfo();
        Instance.RefreshCurrencyTexts();
        Instance.idleTimer = Instance.visibleDuration;
        if (!Instance.isShowing)
        {
            Instance.isShowing = true;
            if (Instance.currencyAnimator != null)
            {
                Instance.currencyAnimator.ResetTrigger(Instance.hideTriggerName);
                Instance.currencyAnimator.SetTrigger(Instance.showTriggerName);
            }
        }
    }
    private void ResolvePlayerInfo()
    {
        if (playerInfo == null && EnemyAI.playerInputForPrefab != null)
            playerInfo = EnemyAI.playerInputForPrefab.GetComponent<PlayerInformation>();
    }
    private void RefreshCurrencyTexts()
    {
        if (playerInfo == null) return;
        if (goldText != null) goldText.text = playerInfo.totalGold.ToString();
        if (fireShardText != null) fireShardText.text = playerInfo.Firecoin.ToString();
        if (waterShardText != null) waterShardText.text = playerInfo.Watercoin.ToString();
        if (earthShardText != null) earthShardText.text = playerInfo.Earthcoin.ToString();
        if (windShardText != null) windShardText.text = playerInfo.Windcoin.ToString();
        if (lightningShardText != null) lightningShardText.text = playerInfo.Lightcoin.ToString();
    }
}