using UnityEngine;
public class WindDashCast : MonoBehaviour, SpellInterface
{
    private Transform casterRef;
    private Vector2 dashDir;
    private float dashSpeed = 8f;
    private float dashDuration = 0.22f;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        casterRef = caster;
        dashDir = ((Vector2)aimDir).normalized;
        // TODO: Disable player input / enable dash i-frames on your player script
    }
    void Update()
    {
        if (casterRef == null)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
            return;
        }
        casterRef.position += (Vector3)(dashDir * dashSpeed * Time.deltaTime);
        transform.position = casterRef.position;
        dashDuration -= Time.deltaTime;
        if (dashDuration <= 0f)
        {
            // TODO: Re-enable player input / disable dash i-frames
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }
}