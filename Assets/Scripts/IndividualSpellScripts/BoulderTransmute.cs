using System.Collections.Generic;
using UnityEngine;

public class TransmuteBoulder : MonoBehaviour, SpellInterface
{
    private float damage;
    private Transform casterRef;
    private SpriteRenderer casterSprite;
    private Vector3 lastCasterPos;
    private float spinSpeed = 540f;
    private float duration = 10f;
    private SpellsList.Element element1;
    private readonly HashSet<Transform> hitEnemies = new HashSet<Transform>();
    private AudioSource audioSource;
    private int buffId = -1;
    private int playerLayer;
    private int enemyLayer;

    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        casterRef = caster;
        lastCasterPos = caster.position;
        casterSprite = caster.GetComponent<SpriteRenderer>();
        element1 = element;
        audioSource = GetComponent<AudioSource>();

        if (casterSprite != null)
            casterSprite.enabled = false;

        playerLayer = caster.gameObject.layer;
        enemyLayer = LayerMask.NameToLayer("Enemies");
        if (enemyLayer != -1)
            Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);

        buffId = CastInputUI.RegisterBuff(Resources.Load<Sprite>("SpellIcons/Boulder Transmute"), duration);
    }

    void Update()
    {
        if (casterRef == null)
        {
            RestorePlayer();
            CastInputUI.UpdateBuff(buffId, 0f);
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
            return;
        }

        Vector3 moveDelta = casterRef.position - lastCasterPos;
        lastCasterPos = casterRef.position;
        transform.position = casterRef.position;

        if (moveDelta.sqrMagnitude > 0.00001f)
        {
            float dirSign = moveDelta.x < -0.001f ? 1f : -1f;
            transform.Rotate(0f, 0f, dirSign * spinSpeed * Time.deltaTime);
        }

        Vector2 knockDir = moveDelta.sqrMagnitude > 0.00001f
            ? ((Vector2)moveDelta).normalized
            : Vector2.up;

        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 1.1f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (hitEnemies.Contains(enemies[i])) continue;

            hitEnemies.Add(enemies[i]);
            if (enemies[i].TryGetComponent(out EnemyAI ai))
            {
                if (audioSource != null) audioSource.Play();
                ai.TakeDamage(damage, element1);
                ai.ApplyKnockback(knockDir, 10f, 0.25f);
            }
        }

        duration -= Time.deltaTime;
        CastInputUI.UpdateBuff(buffId, duration);
        if (duration <= 0f)
        {
            RestorePlayer();
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }

    private void RestorePlayer()
    {
        if (casterSprite != null)
            casterSprite.enabled = true;

        if (enemyLayer != -1)
            Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false);
    }

    private void OnDestroy()
    {
        RestorePlayer();
    }
}