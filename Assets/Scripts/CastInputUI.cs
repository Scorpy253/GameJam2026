using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CastInputUI : MonoBehaviour
{
    public static CastInputUI Instance { get; private set; }

    [Header("Spell UI Elements")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform spellListContainer;
    [SerializeField] private GameObject spellRowPrefab;
    [SerializeField] private Image arrowIconPrefab;
    [SerializeField] private TMP_Text spellsHeaderText;

    [Header("Arena UI Elements (Separate Canvas & Prefab)")]
    [SerializeField] private CanvasGroup arenaCanvasGroup;
    [SerializeField] private RectTransform arenaListContainer;
    [SerializeField] private GameObject arenaRowPrefab;
    [SerializeField] private TMP_Text arenasHeaderText;

    [Header("Buff UI Elements")]
    [SerializeField] private RectTransform buffListContainer;
    [SerializeField] private BuffIconItem buffIconPrefab;

    [Header("Normal Arrow Sprites")]
    [SerializeField] private Sprite upNormal;
    [SerializeField] private Sprite downNormal;
    [SerializeField] private Sprite leftNormal;
    [SerializeField] private Sprite rightNormal;

    [Header("Glowing Arrow Sprites")]
    [SerializeField] private Sprite upGlow;
    [SerializeField] private Sprite downGlow;
    [SerializeField] private Sprite leftGlow;
    [SerializeField] private Sprite rightGlow;

    [Header("Settings")]
    [Range(0.05f, 1f)]
    [SerializeField] private float translucentAlpha = 0.5f;

    private static int nextBuffId = 1;
    private readonly List<GameObject> spawnedRows = new List<GameObject>();
    private readonly List<GameObject> spawnedArenaRows = new List<GameObject>();
    private readonly List<ActiveCooldownRow> activeCooldownRows = new List<ActiveCooldownRow>();

    private struct ActiveCooldownRow
    {
        public Image overlayImage;
        public TMP_Text timerText;
        public float endTime;
        public float totalDuration;
    }

    private void Awake()
    {
        Instance = this;

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (arenaCanvasGroup != null)
        {
            arenaCanvasGroup.alpha = 0f;
            arenaCanvasGroup.interactable = false;
            arenaCanvasGroup.blocksRaycasts = false;
        }

        SetGuideHeadersVisible(false);
    }

    private void Update()
    {
        for (int i = activeCooldownRows.Count - 1; i >= 0; i--)
        {
            ActiveCooldownRow row = activeCooldownRows[i];
            if (row.overlayImage == null)
            {
                activeCooldownRows.RemoveAt(i);
                continue;
            }

            float remaining = row.endTime - Time.time;
            if (remaining <= 0f)
            {
                row.overlayImage.fillAmount = 0f;
                row.overlayImage.enabled = false;
                if (row.timerText != null) row.timerText.text = "";
                activeCooldownRows.RemoveAt(i);
            }
            else
            {
                row.overlayImage.fillAmount = row.totalDuration > 0f ? Mathf.Clamp01(remaining / row.totalDuration) : 0f;
                if (row.timerText != null) row.timerText.text = $"{remaining:0.0}s";
            }
        }
    }

    public static int RegisterBuff(Sprite icon, float totalDuration)
    {
        if (Instance == null || Instance.buffListContainer == null || Instance.buffIconPrefab == null || totalDuration <= 0f)
            return -1;

        int id = nextBuffId++;
        BuffIconItem item = Instantiate(Instance.buffIconPrefab, Instance.buffListContainer);
        item.Initialize(id, icon, totalDuration);
        return id;
    }

    public static void UpdateBuff(int buffId, float remainingDuration)
    {
        if (Instance == null || Instance.buffListContainer == null || buffId < 0)
            return;

        for (int i = 0; i < Instance.buffListContainer.childCount; i++)
        {
            BuffIconItem item = Instance.buffListContainer.GetChild(i).GetComponent<BuffIconItem>();
            if (item != null && item.BuffId == buffId)
            {
                item.UpdateDuration(remainingDuration);
                return;
            }
        }
    }

    public void SetGuideHeadersVisible(bool visible)
    {
        if (spellsHeaderText != null)
        {
            spellsHeaderText.text = "Spells";
            spellsHeaderText.gameObject.SetActive(visible);
        }
        if (arenasHeaderText != null)
        {
            arenasHeaderText.text = "Arenas";
            arenasHeaderText.gameObject.SetActive(visible);
        }
    }

    public void ShowDefaultCastGuide(List<PlayerInputs.ArenaData> arenas)
    {
        SetCastingState(true);
        SetArenaCastingState(true);
        SetGuideHeadersVisible(true);

        if (arenas != null)
        {
            for (int i = 0; i < arenas.Count; i++)
                AddValidArena(arenas[i], 0);
        }

        AddElementStarterGuide(SpellsList.Element.Fire, SpellsList.Arrow.Up, false);
        AddElementStarterGuide(SpellsList.Element.Water, SpellsList.Arrow.Down, false);
        AddElementStarterGuide(SpellsList.Element.Earth, SpellsList.Arrow.Right, false);
        AddElementStarterGuide(SpellsList.Element.Lightning, SpellsList.Arrow.Left, false);
        AddElementStarterGuide(SpellsList.Element.Wind, SpellsList.Arrow.Up, true);
    }

    private void AddElementStarterGuide(SpellsList.Element element, SpellsList.Arrow starterArrow, bool isAny)
    {
        if (spellListContainer == null || spellRowPrefab == null)
            return;

        GameObject rowObj = Instantiate(spellRowPrefab, spellListContainer);
        Image iconImg = rowObj.GetComponent<Image>();
        if (iconImg != null)
            iconImg.sprite = Resources.Load<Sprite>($"ArenaIcons/{element} Arena");

        Transform arrowHolder = rowObj.transform.GetChild(0);
        if (isAny)
        {
            GameObject anyTextObj = new GameObject("AnyText", typeof(RectTransform), typeof(TextMeshProUGUI));
            anyTextObj.transform.SetParent(arrowHolder, false);
            RectTransform textRect = anyTextObj.GetComponent<RectTransform>();
            textRect.anchoredPosition = new Vector2(textRect.anchoredPosition.x, -4f);
            TextMeshProUGUI tmp = anyTextObj.GetComponent<TextMeshProUGUI>();
            tmp.text = "Any";
            tmp.fontSize = 30f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Left;
            tmp.color = Color.white;
            tmp.raycastTarget = false;
        }
        else if (arrowIconPrefab != null)
        {
            Image arrowImg = Instantiate(arrowIconPrefab, arrowHolder);
            arrowImg.sprite = GetArrowSprite(starterArrow, false);
        }

        spawnedRows.Add(rowObj);
    }

    public void SetCastingState(bool isCasting)
    {
        if (canvasGroup != null)
            canvasGroup.alpha = isCasting ? translucentAlpha : 0f;
        SetGuideHeadersVisible(false);
        ClearDisplay();
    }

    public void ClearDisplay()
    {
        activeCooldownRows.Clear();
        for (int i = 0; i < spawnedRows.Count; i++)
        {
            if (spawnedRows[i] != null)
            {
                spawnedRows[i].transform.SetParent(null);
                Destroy(spawnedRows[i]);
            }
        }
        spawnedRows.Clear();
    }

    public void AddValidSpell(EquippedSpells spell, int matchedCount, float cooldownEndTime = 0f, float cooldownDuration = 0f)
    {
        if (spellListContainer == null || spellRowPrefab == null || arrowIconPrefab == null || spell == null)
            return;

        GameObject rowObj = Instantiate(spellRowPrefab, spellListContainer);
        Image iconImg = rowObj.GetComponent<Image>();
        if (iconImg != null)
        {
            Sprite loadedSprite = Resources.Load<Sprite>($"SpellIcons/{spell.SpellName}");
            if (loadedSprite == null)
                Debug.LogWarning($"Icon not found at Resources/SpellIcons/{spell.SpellName}");
            iconImg.sprite = loadedSprite;
        }

        Transform arrowHolder = rowObj.transform.GetChild(0);
        for (int i = 0; i < spell.SpellArrow.Length; i++)
        {
            Image arrowImg = Instantiate(arrowIconPrefab, arrowHolder);
            bool isGlowing = i < matchedCount;
            arrowImg.sprite = GetArrowSprite(spell.SpellArrow[i], isGlowing);
        }

        float remaining = cooldownEndTime - Time.time;
        if (remaining > 0f && cooldownDuration > 0f)
        {
            Image overlay = CreateCooldownOverlay(rowObj.transform, iconImg != null ? iconImg.sprite : null, out TMP_Text cdText);
            overlay.fillAmount = Mathf.Clamp01(remaining / cooldownDuration);
            cdText.text = $"{remaining:0.0}s";

            activeCooldownRows.Add(new ActiveCooldownRow
            {
                overlayImage = overlay,
                timerText = cdText,
                endTime = cooldownEndTime,
                totalDuration = cooldownDuration
            });
        }

        spawnedRows.Add(rowObj);
    }

    private Image CreateCooldownOverlay(Transform rowParent, Sprite iconSprite, out TMP_Text cdText)
    {
        GameObject overlayObj = new GameObject("CooldownOverlay", typeof(RectTransform), typeof(Image));
        overlayObj.transform.SetParent(rowParent, false);
        RectTransform overlayRect = overlayObj.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image overlayImg = overlayObj.GetComponent<Image>();
        overlayImg.sprite = iconSprite;
        overlayImg.color = new Color(0f, 0f, 0f, 0.72f);
        overlayImg.type = Image.Type.Filled;
        overlayImg.fillMethod = Image.FillMethod.Radial360;
        overlayImg.fillOrigin = (int)Image.Origin360.Top;
        overlayImg.fillClockwise = false;
        overlayImg.raycastTarget = false;

        GameObject textObj = new GameObject("CooldownText", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(overlayObj.transform, false);
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = textObj.GetComponent<TextMeshProUGUI>();
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = 18f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        cdText = tmp;

        return overlayImg;
    }

    public void SetArenaCastingState(bool isCasting)
    {
        if (arenaCanvasGroup != null)
            arenaCanvasGroup.alpha = isCasting ? translucentAlpha : 0f;
        SetGuideHeadersVisible(false);
        ClearArenaDisplay();
    }

    public void ClearArenaDisplay()
    {
        for (int i = 0; i < spawnedArenaRows.Count; i++)
        {
            if (spawnedArenaRows[i] != null)
            {
                spawnedArenaRows[i].transform.SetParent(null);
                Destroy(spawnedArenaRows[i]);
            }
        }
        spawnedArenaRows.Clear();
    }

    public void AddValidArena(PlayerInputs.ArenaData arena, int matchedCount)
    {
        if (arenaListContainer == null || arenaRowPrefab == null || arrowIconPrefab == null || arena == null)
            return;

        GameObject rowObj = Instantiate(arenaRowPrefab, arenaListContainer);
        Image iconImg = rowObj.GetComponent<Image>();
        if (iconImg != null)
        {
            Sprite loadedSprite = Resources.Load<Sprite>($"ArenaIcons/{arena.arenaName}");
            if (loadedSprite == null)
                Debug.LogWarning($"Arena icon not found at Resources/ArenaIcons/{arena.arenaName}");
            iconImg.sprite = loadedSprite;
        }

        Transform arrowHolder = rowObj.transform.GetChild(0);
        for (int i = 0; i < arena.arenaArrows.Length; i++)
        {
            Image arrowImg = Instantiate(arrowIconPrefab, arrowHolder);
            bool isGlowing = i < matchedCount;
            arrowImg.sprite = GetArrowSprite(arena.arenaArrows[i], isGlowing);
        }
        spawnedArenaRows.Add(rowObj);
    }

    private Sprite GetArrowSprite(SpellsList.Arrow arrow, bool glowing) => (arrow, glowing) switch
    {
        (SpellsList.Arrow.Up, false) => upNormal,
        (SpellsList.Arrow.Down, false) => downNormal,
        (SpellsList.Arrow.Left, false) => leftNormal,
        (SpellsList.Arrow.Right, false) => rightNormal,
        (SpellsList.Arrow.Up, true) => upGlow,
        (SpellsList.Arrow.Down, true) => downGlow,
        (SpellsList.Arrow.Left, true) => leftGlow,
        (SpellsList.Arrow.Right, true) => rightGlow,
        _ => upNormal
    };
}