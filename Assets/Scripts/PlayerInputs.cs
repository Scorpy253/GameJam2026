using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;

public class PlayerInputs : MonoBehaviour
{
    public static SpellsList.Element CurrentArenaElement { get; private set; } = SpellsList.Element.Wind;
    public bool MovementLocked { get; set; }
    public Vector2 CurrentMoveInput => moveInput;
    public float CurrentMoveSpeed => playerInfo != null ? (playerInfo.MVSPD + bonusMoveSpeed) : 5f;
    [System.Serializable]
    public class ArenaData
    {
        public string arenaName;
        public SpellsList.Element element;
        public SpellsList.Arrow[] arenaArrows;
        public string floorResourcePath;
        public string effectResourcePath;
        [HideInInspector] public bool ignored;
        public ArenaData(string name, SpellsList.Element elem, string resourcePath, string effectPath, SpellsList.Arrow a1, SpellsList.Arrow a2, SpellsList.Arrow a3)
        {
            arenaName = name;
            element = elem;
            floorResourcePath = resourcePath;
            effectResourcePath = effectPath;
            arenaArrows = new SpellsList.Arrow[] { a1, a2, a3 };
        }
    }

    private class ActiveCooldown
    {
        public float endTime;
        public float totalDuration;
    }

    public List<SpellsList.Arrow> castingPress = new List<SpellsList.Arrow>();
    private Vector2 moveInput;
    private Rigidbody2D mybody;
    public bool Casting = false;
    public Coroutine shiftRoutine;
    private SpellExecutor spellExecutor;
    private PlayerInformation playerInfo;
    private InputAction shiftAction;
    private CastInputUI castInputUI;
    [SerializeField] private SpriteRenderer ArenaFloor;
    [SerializeField] private SpriteRenderer ArenaWall1;
    [SerializeField] private SpriteRenderer ArenaWall2;
    [SerializeField] private SpriteRenderer ArenaIcon;
    private Animator animator;
    private Vector3 lastMoveDir = Vector3.right;
    private Coroutine speedBuffRoutine;
    private float bonusMoveSpeed = 0f;
    private int speedBuffId = -1;
    private readonly Dictionary<int, ActiveCooldown> activeCooldowns = new Dictionary<int, ActiveCooldown>();
    private readonly List<int> expiredCooldownSlots = new List<int>();

    [Header("Arena Settings")]
    [SerializeField] private Transform arenaEffectContainer;
    [SerializeField] private Animator arenaAnimator;
    [SerializeField] private ParticleSystem arenaSwapParticles;
    [SerializeField] private CanvasGroup whiteFlashCanvas;
    [SerializeField] private float flashDuration = 0.25f;
    private Coroutine flashRoutine;
    private ArenaEffectBase activeArenaEffect;

    private List<ArenaData> arenas = new List<ArenaData>()
    {
        new ArenaData("Fire Arena",      SpellsList.Element.Fire,      "Arenas/FireArena",      "ArenaEffects/FireEffect",      SpellsList.Arrow.Up,    SpellsList.Arrow.Up,    SpellsList.Arrow.Right),
        new ArenaData("Water Arena",     SpellsList.Element.Water,     "Arenas/WaterArena",     "ArenaEffects/WaterEffect",     SpellsList.Arrow.Down,  SpellsList.Arrow.Left,  SpellsList.Arrow.Down),
        new ArenaData("Earth Arena",     SpellsList.Element.Earth,     "Arenas/EarthArena",     "ArenaEffects/EarthEffect",     SpellsList.Arrow.Down,  SpellsList.Arrow.Right, SpellsList.Arrow.Down),
        new ArenaData("Wind Arena",      SpellsList.Element.Wind,      "Arenas/WindArena",      "ArenaEffects/WindEffect",      SpellsList.Arrow.Up,    SpellsList.Arrow.Right, SpellsList.Arrow.Left),
        new ArenaData("Lightning Arena", SpellsList.Element.Lightning, "Arenas/LightningArena", "ArenaEffects/LightningEffect", SpellsList.Arrow.Right, SpellsList.Arrow.Up,    SpellsList.Arrow.Right)
    };

    void Start()
    {
        mybody = GetComponent<Rigidbody2D>();
        playerInfo = GetComponent<PlayerInformation>();
        spellExecutor = GetComponent<SpellExecutor>();
        shiftAction = GetComponent<PlayerInput>().actions["Shift"];
        castInputUI = GetComponent<CastInputUI>();
        animator = GetComponent<Animator>();

        CurrentArenaElement = SpellsList.Element.Wind;
        ApplyArenaVisuals(SpellsList.Element.Wind, "Arenas/WindArena");
        SpawnArenaEffect("ArenaEffects/WindEffect");
        MusicManager.PlayArenaMusic(SpellsList.Element.Wind);

        if (castInputUI != null)
        {
            castInputUI.SetCastingState(false);
            castInputUI.SetArenaCastingState(false);
        }
    }

    void Update()
    {
        if (PauseManager.IsPaused || activeCooldowns.Count == 0) return;

        expiredCooldownSlots.Clear();
        foreach (var kvp in activeCooldowns)
        {
            if (Time.time >= kvp.Value.endTime)
                expiredCooldownSlots.Add(kvp.Key);
        }

        for (int i = 0; i < expiredCooldownSlots.Count; i++)
        {
            activeCooldowns.Remove(expiredCooldownSlots[i]);
        }
    }

    public void OnPause(InputValue value)
    {
        if (value.isPressed)
            PauseManager.TogglePause();
    }

    public void OnMove(InputValue moving)
    {
        if (PauseManager.IsPaused)
        {
            moveInput = Vector2.zero;
            UpdateMoveAnimation(Vector2.zero);
            return;
        }
        moveInput = moving.Get<Vector2>();
        UpdateMoveAnimation(moveInput);
    }

    private void UpdateMoveAnimation(Vector2 input)
    {
        int dir = 0;

        if (input.sqrMagnitude > 0.01f)
        {
            if (Mathf.Abs(input.y) >= Mathf.Abs(input.x))
                dir = input.y < 0f ? 1 : 2;
            else
                dir = input.x < 0f ? 3 : 4;
        }
        animator.SetInteger("Direction", dir);
        animator.SetInteger("Idling", dir);
    }

    public void OnShift(InputValue shift)
    {
        if (PauseManager.IsPaused) return;
        if (shift.isPressed)
        {
            if (shiftRoutine == null)
            {
                shiftRoutine = StartCoroutine(WhileHoldingShift());
            }
        }
    }

    public void ApplySpeedBuff(float amount, float duration, Sprite buffIcon = null)
    {
        if (speedBuffRoutine != null)
        {
            StopCoroutine(speedBuffRoutine);
            if (speedBuffId >= 0)
            {
                CastInputUI.UpdateBuff(speedBuffId, 0f);
                speedBuffId = -1;
            }
        }
        speedBuffRoutine = StartCoroutine(SpeedBuffCoroutine(amount, duration, buffIcon));
    }

    private IEnumerator SpeedBuffCoroutine(float amount, float duration, Sprite buffIcon)
    {
        Sprite icon = buffIcon != null ? buffIcon : Resources.Load<Sprite>("BuffIcons/SpeedBuff");
        if (icon != null)
            speedBuffId = CastInputUI.RegisterBuff(icon, duration);

        bonusMoveSpeed = amount;
        float remaining = duration;

        while (remaining > 0f)
        {
            remaining -= Time.deltaTime;
            if (speedBuffId >= 0)
                CastInputUI.UpdateBuff(speedBuffId, remaining);
            yield return null;
        }

        if (speedBuffId >= 0)
        {
            CastInputUI.UpdateBuff(speedBuffId, 0f);
            speedBuffId = -1;
        }
        bonusMoveSpeed = 0f;
        speedBuffRoutine = null;
    }

    private IEnumerator WhileHoldingShift()
    {
        if (castInputUI != null)
        {
            castInputUI.SetCastingState(true);
            castInputUI.SetArenaCastingState(true);
        }
        while (shiftAction.IsPressed() && !PauseManager.IsPaused)
        {
            Casting = true;
            yield return null;
        }
        Casting = false;
        castingPress.Clear();
        if (castInputUI != null)
        {
            castInputUI.SetCastingState(false);
            castInputUI.SetArenaCastingState(false);
        }
        ResetIgnoredSpells();
        ResetIgnoredArenas();
        shiftRoutine = null;
    }

    public void OnCast(InputValue casting)
    {
        if (PauseManager.IsPaused || !Casting) return;

        Vector2 dir = casting.Get<Vector2>();
        SpellsList.Arrow pressedArrow;

        if (dir.y > 0.5f) pressedArrow = SpellsList.Arrow.Up;
        else if (dir.y < -0.5f) pressedArrow = SpellsList.Arrow.Down;
        else if (dir.x < -0.5f) pressedArrow = SpellsList.Arrow.Left;
        else if (dir.x > 0.5f) pressedArrow = SpellsList.Arrow.Right;
        else return;

        castingPress.Add(pressedArrow);
        int c = castingPress.Count - 1;

        bool matchedSpell = CheckSpells(pressedArrow, c, out bool completedSpell);
        if (completedSpell) return;

        bool matchedArena = CheckArenas(pressedArrow, c, out bool completedArena);
        if (completedArena) return;

        if (!matchedSpell && !matchedArena)
            ResetCastingSequence();
    }

    private void ResetCastingSequence()
    {
        castingPress.Clear();
        ResetIgnoredSpells();
        ResetIgnoredArenas();
        if (castInputUI != null)
        {
            castInputUI.SetCastingState(true);
            castInputUI.SetArenaCastingState(true);
        }
    }

    bool CheckSpells(SpellsList.Arrow input, int c, out bool completed)
    {
        completed = false;
        bool anyMatched = false;

        if (castInputUI != null)
            castInputUI.ClearDisplay();

        foreach (EquippedSpells Arrows in playerInfo.currentSpells)
        {
            if (Arrows.SpellArrow.Length > c && !Arrows.ignored)
            {
                if (input == Arrows.SpellArrow[c])
                {
                    anyMatched = true;
                    if (Arrows.SpellArrow.Length == c + 1)
                    {
                        completed = true;
                        if (activeCooldowns.TryGetValue(Arrows.SpellSlot, out ActiveCooldown existingCd) && Time.time < existingCd.endTime)
                        {
                            ResetCastingSequence();
                            return true;
                        }

                        spellExecutor.CastSpellFromSlot(Arrows.SpellSlot, lastMoveDir);

                        if (Arrows.SpellCooldown > 0f)
                        {
                            activeCooldowns[Arrows.SpellSlot] = new ActiveCooldown
                            {
                                endTime = Time.time + Arrows.SpellCooldown,
                                totalDuration = Arrows.SpellCooldown
                            };
                        }
                        ResetCastingSequence();
                        return true;
                    }
                    if (castInputUI != null)
                    {
                        float endTime = 0f;
                        float totalDuration = 0f;
                        if (activeCooldowns.TryGetValue(Arrows.SpellSlot, out ActiveCooldown cd) && Time.time < cd.endTime)
                        {
                            endTime = cd.endTime;
                            totalDuration = cd.totalDuration;
                        }
                        castInputUI.AddValidSpell(Arrows, c + 1, endTime, totalDuration);
                    }
                    continue;
                }
                else
                {
                    Arrows.ignored = true;
                }
            }
        }
        return anyMatched;
    }

    bool CheckArenas(SpellsList.Arrow input, int c, out bool completed)
    {
        completed = false;
        bool anyMatched = false;

        if (castInputUI != null)
            castInputUI.ClearArenaDisplay();

        foreach (ArenaData arena in arenas)
        {
            if (arena.arenaArrows.Length > c && !arena.ignored)
            {
                if (input == arena.arenaArrows[c])
                {
                    anyMatched = true;
                    if (arena.arenaArrows.Length == c + 1)
                    {
                        completed = true;
                        SwapArena(arena);
                        ResetCastingSequence();
                        return true;
                    }
                    if (castInputUI != null)
                        castInputUI.AddValidArena(arena, c + 1);
                    continue;
                }
                else
                {
                    arena.ignored = true;
                }
            }
        }
        return anyMatched;
    }

    private void SwapArena(ArenaData arena)
    {
        CurrentArenaElement = arena.element;
        MusicManager.PlayArenaMusic(arena.element);
        ApplyArenaVisuals(arena.element, arena.floorResourcePath);

        ClearActiveArenaEffect();
        SpawnArenaEffect(arena.effectResourcePath);

        if (arenaAnimator != null)
            arenaAnimator.SetTrigger("Swap");

        if (arenaSwapParticles != null)
        {
            arenaSwapParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            arenaSwapParticles.Play();
        }

        if (whiteFlashCanvas != null)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(WhiteFlashRoutine());
        }
    }

    private void ApplyArenaVisuals(SpellsList.Element element, string floorPath)
    {
        if (ArenaFloor != null && !string.IsNullOrEmpty(floorPath))
        {
            Sprite loadedFloor = Resources.Load<Sprite>(floorPath);
            if (loadedFloor != null)
                ArenaFloor.sprite = loadedFloor;
            else
                Debug.LogWarning($"Arena floor sprite not found at Resources/{floorPath}");
        }

        string wall1Path = $"Arenas/{element}Wall1";
        if (ArenaWall1 != null)
        {
            Sprite loadedWall1 = Resources.Load<Sprite>(wall1Path);
            if (loadedWall1 != null)
                ArenaWall1.sprite = loadedWall1;
            else
                Debug.LogWarning($"Arena wall 1 sprite not found at Resources/{wall1Path}");
        }

        string wall2Path = $"Arenas/{element}Wall2";
        if (ArenaWall2 != null)
        {
            Sprite loadedWall2 = Resources.Load<Sprite>(wall2Path);
            if (loadedWall2 != null)
                ArenaWall2.sprite = loadedWall2;
            else
                Debug.LogWarning($"Arena wall 2 sprite not found at Resources/{wall2Path}");
        }
        string iconpath = $"ArenaIcons/{element} Arena";
        if (ArenaIcon != null)
        {
            Sprite loadedIcon = Resources.Load<Sprite>(iconpath);
            if (loadedIcon != null)
                ArenaIcon.sprite = loadedIcon;
        }
    }

    private void SpawnArenaEffect(string effectResourcePath)
    {
        if (string.IsNullOrEmpty(effectResourcePath))
            return;

        ArenaEffectBase effectPrefab = Resources.Load<ArenaEffectBase>(effectResourcePath);
        if (effectPrefab == null)
            return;

        Transform parent = arenaEffectContainer != null ? arenaEffectContainer : null;
        activeArenaEffect = Instantiate(effectPrefab, parent);
        activeArenaEffect.OnArenaEnter();
    }

    private void ClearActiveArenaEffect()
    {
        if (activeArenaEffect != null)
        {
            activeArenaEffect.OnArenaExit();
            Destroy(activeArenaEffect.gameObject);
            activeArenaEffect = null;
        }
    }

    private IEnumerator WhiteFlashRoutine()
    {
        whiteFlashCanvas.alpha = 1f;
        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            whiteFlashCanvas.alpha = Mathf.Lerp(1f, 0f, elapsed / flashDuration);
            yield return null;
        }

        whiteFlashCanvas.alpha = 0f;
        flashRoutine = null;
    }

    private void ResetIgnoredSpells()
    {
        foreach (EquippedSpells spell in playerInfo.currentSpells)
        {
            spell.ignored = false;
        }
    }

    private void ResetIgnoredArenas()
    {
        foreach (ArenaData arena in arenas)
        {
            arena.ignored = false;
        }
    }

    void FixedUpdate()
    {
        if (PauseManager.IsPaused || MovementLocked)
        {
            mybody.linearVelocity = Vector2.zero;
            return;
        }
        mybody.linearVelocity = moveInput * (playerInfo.MVSPD + bonusMoveSpeed) + WindArena.CurrentWindVelocity;
        if (moveInput != Vector2.zero)
            lastMoveDir = moveInput.normalized;
    }
}