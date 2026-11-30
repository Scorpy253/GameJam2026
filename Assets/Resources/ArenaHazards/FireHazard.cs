using System;
using UnityEngine;

public class FireHazard : MonoBehaviour
{
    private const int DamagePerTick = 8;
    private const float TickInterval = 0.75f;
    private const float LifeTime = 14f;
    [SerializeField] private float warmupDelay = 2f;
    private float warmupTimer;
    private float tickTimer;
    private float lifeTimer;
    private Action onDespawn;
    private Animator anim;
    private bool isExtinguishing;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        lifeTimer = LifeTime;
    }

    public void Init(Action onDespawnCallback)
    {
        onDespawn = onDespawnCallback;
        warmupTimer = warmupDelay;
    }

    private void Update()
    {
        if (warmupTimer > 0f)
        {
            warmupTimer -= Time.deltaTime;
            return;
        }
        if (isExtinguishing) return;

        if (tickTimer > 0f)
            tickTimer -= Time.deltaTime;

        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            isExtinguishing = true;
            if (anim != null)
                anim.SetBool("End", true);
            else
                DestroyMe();
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isExtinguishing || tickTimer > 0f) return;
        if (!other.CompareTag("Player")) return;

        tickTimer = TickInterval;
        if (other.TryGetComponent(out PlayerInformation hp))
            hp.TakeDamage(DamagePerTick,this.transform);
    }

    public void DestroyMe()
    {
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        onDespawn?.Invoke();
    }
}