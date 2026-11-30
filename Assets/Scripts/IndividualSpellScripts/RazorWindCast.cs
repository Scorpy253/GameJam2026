using UnityEngine;
public class RazorWindCast : MonoBehaviour, SpellInterface
{
    public GameObject razorWindChildPrefab;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        transform.rotation = Quaternion.identity;
        float bladeDamage = finalDamage * 0.4f;
        float baseAngle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
        float[] arcOffsets = { -115f, 115f, 180f };
        for (int i = 0; i < arcOffsets.Length; i++)
        {
            float launchAngle = baseAngle + arcOffsets[i];
            float rad = launchAngle * Mathf.Deg2Rad;
            Vector2 launchDir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            GameObject blade = Instantiate(razorWindChildPrefab, caster.position, Quaternion.Euler(0f, 0f, launchAngle));
            blade.GetComponent<RazorWindChild>().Init(launchDir, bladeDamage, element);
        }
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}