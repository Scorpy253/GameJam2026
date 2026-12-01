using System.Collections.Generic;
using UnityEngine;
public class LightningWaveCast : MonoBehaviour, SpellInterface
{
    private float damage;
    private Vector2 velocity;
    private float lifeTime = 1.8f;
    private bool isDying = false;
    private Animator anim;
    private readonly HashSet<Transform> hitEnemies = new HashSet<Transform>();
    private SpellsList.Element elem;
    private AudioSource audio;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        anim = GetComponent<Animator>();
        Vector2 dir = ((Vector2)aimDir).normalized;
        velocity = dir * 11f;
        elem = element;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        audio = GetComponent<AudioSource>();
        if(caster.GetComponent<PlayerInformation>())
        {
            audio.Play();
        }
    }
    void Update()
    {
        if (isDying) return;
        SpellHelper.MoveDirectionP(transform, ref velocity, 0f, 0f, Time.deltaTime);
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 1.6f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (hitEnemies.Contains(enemies[i])) continue;
            hitEnemies.Add(enemies[i]);
            if (enemies[i].TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(damage, elem);
                ai.ApplySlow(0.3f, 1.2f);
            }
        }
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0f)
        {
            isDying = true;
            if (anim != null) anim.SetBool("Died", true);
            else DestroyMe();
        }
    }
    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}