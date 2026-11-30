using UnityEngine;

public class FlameBlastCast : MonoBehaviour, SpellInterface
{
    private float duration = 10f;
    private float damage;
    private bool detonated;
    private Animator anim;
    private Vector2 target;
    private SpellsList.Element elem;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        anim = GetComponent<Animator>();
        target = ((Vector2)aimDir).normalized * 12f;
        elem = element;
    }
    // Update is called once per frame
    void Update()
    {
        if (detonated) return;
        SpellHelper.MoveDirectionP(this.transform, ref target, 0, 0, Time.deltaTime);
        duration -= Time.deltaTime;
        if (duration <= 0)
        {
            detonated = true;
            GetComponent<CircleCollider2D>().enabled = false;
            anim.SetBool("Died", true);
        }
    }
    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (detonated || ((1 << collision.gameObject.layer) & LayerMask.GetMask("Enemies","Walls")) == 0) return;
        detonated = true;
        GetComponent<CircleCollider2D>().enabled = false;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 2.5f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < hits.Length; i++)
        {
            hits[i].GetComponent<EnemyAI>()?.TakeDamage(damage, elem);
        }
        anim.SetBool("Died", true);
    }
}