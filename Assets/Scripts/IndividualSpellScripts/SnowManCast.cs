using System.Threading;
using UnityEngine;
public class SnowManCast : MonoBehaviour, SpellInterface
{
    public static Transform ActiveSnowMan;
    private float duration = 7.5f;
    private float damage;
    private bool detonated;
    private Animator anim;
    private SpellsList.Element element1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        anim = GetComponent<Animator>();
        transform.rotation = Quaternion.identity;
        Transform target = SpellHelper.FindNearestEnemy(caster.position, 8, LayerMask.GetMask("Enemies"));
        transform.position = target != null ? target.position : caster.position;
        element1 = element;
        ActiveSnowMan = transform;
    }
    // Update is called once per frame
    void Update()
    {
        if (detonated) return;
        duration -= Time.deltaTime;
        if (duration <= 0)
        {
            Detonate();
        }
    }
    void Detonate()//Is called on whatever causes the spell to die, like duration or impact.
    {
        detonated = true;
        anim.SetBool("Died", true);
    }
    public void DealDamage()//Is called on whatever impact frame the spell has, since it impacted.
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 4f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < hits.Length; i++)
        {
            hits[i].GetComponent<EnemyAI>()?.TakeDamage(damage, element1);
        }
    }
    public void DestroyMe() //after the Died animation ends.
    {
        if (ActiveSnowMan == transform) ActiveSnowMan = null;
        SpellHelper.DetachAudio(transform);
        Destroy(this.gameObject);
    }
    private void OnDestroy()
    {
        if (ActiveSnowMan == transform) ActiveSnowMan = null;
    }
}