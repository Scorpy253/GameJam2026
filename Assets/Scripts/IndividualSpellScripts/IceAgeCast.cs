using UnityEngine;

public class IceAgeCast : MonoBehaviour, SpellInterface
{
    private float tickDamage;
    private float duration = 15f;
    private float tickTimer;
    private Transform camTransform;
    private SpellsList.Element elem;
    private int buffId = -1;

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        tickDamage = finalDamage * 0.35f;
        camTransform = Camera.main.transform;
        elem = element;
        transform.SetParent(camTransform, false);
        transform.localPosition = new Vector3(0f, 0f, 10f);
        transform.rotation = Quaternion.identity;
        FeedbackManager.Overlay(new Color32(110, 255, 241, 255), 0.42f, 0.15f, duration);
        buffId = CastInputUI.RegisterBuff(Resources.Load<Sprite>("SpellIcons/Ice Age"), duration);
    }

    void Update()
    {
        if (camTransform == null)
        {
            CastInputUI.UpdateBuff(buffId, 0f);
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
            return;
        }

        tickTimer += Time.deltaTime;
        if (tickTimer >= 0.8f)
        {
            tickTimer = 0f;
            Transform[] enemies = SpellHelper.FindEnemiesInRadius((Vector2)camTransform.position, 15f, LayerMask.GetMask("Enemies"));
            for (int i = 0; i < enemies.Length; i++)
            {
                if (enemies[i].TryGetComponent(out EnemyAI ai))
                {
                    ai.TakeDamage(tickDamage, elem);
                    ai.ApplySlow(0f, 1.5f);
                }
            }
        }

        duration -= Time.deltaTime;
        CastInputUI.UpdateBuff(buffId, duration);
        if (duration <= 0f)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }
}