using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;
public class PlayerInformation : MonoBehaviour
{
    public int BaseHP = 100;
    public int MaxHP = 100;
    public float MVSPD = 2f;
    public int BaseDMG = 10;
    public int totalGold = 0;
    public int Firecoin = 0;
    public int Watercoin = 0;
    public int Earthcoin = 0;
    public int Windcoin = 0;
    public int Lightcoin = 0;
    public List<EquippedSpells> currentSpells = new List<EquippedSpells>();
    private int startingHP;
    private float startingSpeed;
    private int startingDmg;
    private bool HasCrystalGuard = false;
    private bool HasWindCushion = false;
    private GameObject HCG;
    private GameObject HWC;
    [SerializeField] private GameObject youDiedCanvas;
    private AudioSource audio;
    private bool isDead = false;
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.25f, 0.25f, 0.85f);
        Gizmos.DrawWireSphere(transform.position, 4f);
    }
    void Awake()
    {
        startingHP = BaseHP;
        startingSpeed = MVSPD;
        startingDmg = BaseDMG;
        audio = GetComponent<AudioSource>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadFromSave();
    }
    // Update is called once per frame
    void Update()
    {

    }
    public void LoadFromSave()
    {
        SaveData data = SaveSystem.Load();
        BaseHP = startingHP + (data.hpLevel * 10);
        MaxHP = BaseHP;
        MVSPD = startingSpeed + (data.speedLevel * 0.25f);
        BaseDMG = startingDmg + (data.dmgLevel * 3);
        totalGold = data.totalGold;
        Firecoin = data.Firecoin;
        Watercoin = data.Watercoin;
        Earthcoin = data.Earthcoin;
        Windcoin = data.Windcoin;
        Lightcoin = data.Lightcoin;

        currentSpells = new List<EquippedSpells>(data.equippedSpells);
    }
    public void AddSpellToEquips(SpellsList spelltoadd, int slot)
    {
        currentSpells.RemoveAll(s => s.SpellName == spelltoadd.spellName);
        EquippedSpells newEquip = new EquippedSpells(spelltoadd, slot);
        for (int i = 0; i < currentSpells.Count; i++)
        {
            if (currentSpells[i].SpellSlot == slot)
            {
                currentSpells[i] = newEquip;
                SaveCurrentData();
                return;
            }
        }
        currentSpells.Add(newEquip);
        SaveCurrentData();
    }
    public void SaveCurrentData()
    {
        SaveData data = SaveSystem.Load();
        data.totalGold = totalGold;
        data.Firecoin = Firecoin;
        data.Watercoin = Watercoin;
        data.Earthcoin = Earthcoin;
        data.Windcoin = Windcoin;
        data.Lightcoin = Lightcoin;
        data.equippedSpells = new List<EquippedSpells>(currentSpells);
        SaveSystem.Save(data);
    }
    public void ApplyCG(GameObject CG)
    {
        HCG = CG;
        HasCrystalGuard = true;
    }
    public void ApplyWC(GameObject WC)
    {
        HWC = WC;
        HasWindCushion = true;
    }
    public void TakeDamage(int totalDmg, Transform hitter)
    {
        if (isDead) return;

        if (HasCrystalGuard)
        {
            if (HCG != null && HCG.GetComponent<CrystalGuardCast>().AbsorbHit(hitter))
            {
                return;
            }
            else
            {
                HCG = null;
                HasCrystalGuard = false;
            }
        }

        if (HasWindCushion)
        {
            if (HWC != null)
            {
                HWC.GetComponent<WindCushionCast>().TriggerCushion();
                HWC = null;
                HasWindCushion = false;
                return;
            }
        }
        Debug.Log($"[TakeDamage] Frame: {Time.frameCount} | Damage: {totalDmg} | HP Before: {BaseHP} | Attacker: {hitter.name}");
        BaseHP = Mathf.Max(0, BaseHP - totalDmg);
        PlayerHUDUI.UpdateHealth(BaseHP, MaxHP);
        GetComponent<HitFlash>()?.Flash();
        audio.Play();
       
        if (BaseHP <= 0)
            Endgame();
    }

    public void Endgame()
    {
        if (isDead) return;
        isDead = true;
        GameTimer.Instance?.StopTimer();
        StartCoroutine(EndgameRoutine());
    }

    private IEnumerator EndgameRoutine()
    {
        if (youDiedCanvas != null)
            youDiedCanvas.SetActive(true);
        SaveCurrentData();
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(3.5f);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (MenuAnimationManager.instance != null)
            MenuAnimationManager.instance.FadeToScene("MainMenu");
        else
            SceneManager.LoadScene("MainMenu");
    }
}
[System.Serializable]
public class EquippedSpells
{
    public string SpellName;
    public int SpellDmg;
    public float SpellScaling;
    public int SpellSlot;
    public SpellsList.Arrow[] SpellArrow;
    public float SpellCooldown;
    public bool ignored;
    public SpellsList.Element SpellElement;
    public EquippedSpells(SpellsList data, int slot)
    {
        SpellName = data.spellName;
        SpellDmg = data.baseDamage;
        SpellScaling = data.scaling;
        SpellSlot = slot;
        SpellArrow = data.sequence.ToArray();
        SpellCooldown = data.spellCooldown;
        SpellElement = data.element;
        ignored = data.Ignore;
    }
}