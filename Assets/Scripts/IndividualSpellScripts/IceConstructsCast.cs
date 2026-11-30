using UnityEngine;

public class IceConstructsCast : MonoBehaviour, SpellInterface
{
    public GameObject iceWandChildPrefab;
    public GameObject iceballPrefab;
    private int wandCount = 3;
    private float duration = 10f;
    private int buffId = -1;

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        transform.rotation = Quaternion.identity;
        float wandDamage = finalDamage * 0.5f;

        for (int i = 0; i < wandCount; i++)
        {
            float startAngle = (360f / wandCount) * i;
            GameObject wand = Instantiate(iceWandChildPrefab, caster.position, Quaternion.identity);
            wand.GetComponent<IceWandChild>().Init(caster, iceballPrefab, wandDamage, startAngle);
        }

        buffId = CastInputUI.RegisterBuff(Resources.Load<Sprite>("SpellIcons/Ice Constructs"), duration);
    }
    void Update()
    {
        duration -= Time.deltaTime;
        CastInputUI.UpdateBuff(buffId, duration);

        if (duration <= 0f)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }
}