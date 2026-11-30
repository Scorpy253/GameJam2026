using UnityEngine;

public class ArenaLightningBolt : MonoBehaviour
{
    [SerializeField] private float strikeRadius = 1.6f;
    [SerializeField] private float enemyDamage = 25f;
    [SerializeField] private int playerDamage = 12;

    private bool hasTriggered;

    // Call this from an Animation Event on the lightning impact frame
    public void TriggerStrikeDamage()
    {
        if (hasTriggered) return;
        hasTriggered = true;

        LayerMask hitMask = LayerMask.GetMask("Enemies", "Player");
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, strikeRadius, hitMask);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] == null) continue;

            if (hits[i].TryGetComponent(out EnemyAI ai))
                ai.TakeDamage(enemyDamage, SpellsList.Element.Lightning);
            else if (hits[i].CompareTag("Player") && hits[i].TryGetComponent(out PlayerInformation hp))
                hp.TakeDamage(playerDamage, transform);
        }
    }

    // Optional: call this from an Animation Event at the end of the clip
    public void DestroyBolt()
    {
        Destroy(gameObject);
    }
}