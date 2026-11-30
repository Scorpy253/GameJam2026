using UnityEngine;

public class ThunderBoltChild : MonoBehaviour
{
    private float damage;
    private SpellsList.Element elem;
    private Animator anim;
    public void Init(float dmg, SpellsList.Element element)
    {
        damage = dmg;
        elem = element;
        anim = GetComponent<Animator>();
    }
    public void DealDamage()
    {
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 1.8f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i].TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(damage, elem);
            }
        }
        anim.SetBool("Died", true);
    }

    void DestroyMe()
    {
        Destroy(gameObject);
    }
}