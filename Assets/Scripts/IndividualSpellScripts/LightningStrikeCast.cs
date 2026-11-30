using UnityEngine;
public class LightningStrikeCast : MonoBehaviour, SpellInterface
{
    private float damage;
    private Animator anim;
    private Transform target;
    private SpellsList.Element elem;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        anim = GetComponent<Animator>();
        transform.rotation = Quaternion.identity;
        target = SpellHelper.FindNearestEnemy(caster.position, 100f, LayerMask.GetMask("Enemies"));
        transform.position = target != null ? target.position : caster.position;
        transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        elem = element;
    }
    void Update()
    {
        if (target != null && !anim.GetBool("Died"))
        {
            Vector3 targetPos = target.position;
            transform.position = new Vector3(targetPos.x - 0.5f, targetPos.y + 2.1f, targetPos.z);
        }
    }
    void KillEnemy()
    {
        anim.SetBool("Died", true);
    }
    public void DealDamage()
    {
        if (target != null)
        {
            target.GetComponent<EnemyAI>()?.TakeDamage(damage, elem);
        }
        KillEnemy();
    }
    public void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(this.gameObject);
    }
}