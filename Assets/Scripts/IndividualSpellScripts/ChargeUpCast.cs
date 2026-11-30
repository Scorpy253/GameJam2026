using System.Collections.Generic;
using UnityEngine;

public class ChargeUpCast : MonoBehaviour, SpellInterface
{
    private Transform casterRef;
    private float duration = 12f;
    private float bonusPerUniqueSpell = 0.15f;
    private readonly HashSet<string> uniqueSpellsCast = new HashSet<string>();
    private int buffId = -1;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        casterRef = caster;
        transform.rotation = Quaternion.identity;
        caster.GetComponent<SpellExecutor>().ApplyChargeUp(gameObject);
        buffId = CastInputUI.RegisterBuff(Resources.Load<Sprite>("SpellIcons/Charge Up"), duration);
    }
    public void RecordSpellCast(string spellName)
    {
        if (spellName == "Charge Up") return;
        uniqueSpellsCast.Add(spellName);
    }
    public float GetDamageMultiplier()
    {
        return 1f + (uniqueSpellsCast.Count * bonusPerUniqueSpell);
    }
    void Update()
    {
        if (casterRef == null)
        {
            CastInputUI.UpdateBuff(buffId, 0f);
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
            return;
        }
        transform.position = casterRef.position;
        duration -= Time.deltaTime;
        CastInputUI.UpdateBuff(buffId, duration);
        if (duration <= 0f)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }
}