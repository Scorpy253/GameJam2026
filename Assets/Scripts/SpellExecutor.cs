using System.Collections.Generic;
using UnityEngine;

public class SpellExecutor : MonoBehaviour
{
    private static readonly Dictionary<string, GameObject> spellCache = new Dictionary<string, GameObject>();
    private PlayerInformation playerInfo;
    private GameObject ChargeUp = null;

    private void Awake()
    {
        playerInfo = GetComponent<PlayerInformation>();
    }
    public void ApplyChargeUp(GameObject CU)
    {
        ChargeUp = CU;
    }
    private void RouteAudioToSFX(GameObject spellObject)
    {
        if (spellObject == null || MusicManager.Instance == null || MusicManager.Instance.sfxGroup == null)
            return;

        foreach (AudioSource source in spellObject.GetComponentsInChildren<AudioSource>(true))
        {
            source.outputAudioMixerGroup = MusicManager.Instance.sfxGroup;
        }
    }
    public void CastSpellFromSlot(int targetSlot, Vector3 aimDir)
    {
        EquippedSpells equipped = playerInfo.currentSpells.Find(s => s.SpellSlot == targetSlot);
        if (equipped == null) return;
        GameObject prefab = GetSpellPrefab(equipped.SpellName);
        if (prefab == null) return;
        float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
        float totalDamage = equipped.SpellDmg + (playerInfo.BaseDMG * equipped.SpellScaling);
        GameObject spawned = Instantiate(prefab, transform.position, Quaternion.Euler(0f, 0f, angle));
        RouteAudioToSFX(spawned);
        if (ChargeUp != null)
        {
            ChargeUp.GetComponent<ChargeUpCast>().RecordSpellCast(equipped.SpellName);
            totalDamage *= ChargeUp.GetComponent<ChargeUpCast>().GetDamageMultiplier();
        }
        if (spawned.TryGetComponent(out SpellInterface spell))
            spell.OnCasting(aimDir, totalDamage, transform, equipped.SpellElement);
        if(ChargeUp != null)
        {
            ChargeUp.GetComponent<ChargeUpCast>().RecordSpellCast(equipped.SpellName);
        }
    }

    private GameObject GetSpellPrefab(string spellName)
    {
        if (spellCache.TryGetValue(spellName, out GameObject cached))
            return cached;
        GameObject loaded = Resources.Load<GameObject>($"SpellPrefabs/{spellName}");
        if (loaded != null)
            spellCache[spellName] = loaded;
        return loaded;
    }
}