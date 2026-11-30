using UnityEngine;
public class LightningballCast : MonoBehaviour, SpellInterface
{
    private float duration = 5f;
    private float damage;
    private bool detonated;
    private Animator anim;
    private Vector2 target;
    private float shockTimer;
    private SpellsList.Element elem;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        damage = finalDamage;
        anim = GetComponent<Animator>();
        target = ((Vector2)aimDir).normalized * 2f;
        elem = element;
    }
    // Update is called once per frame
    void Update()
    {
        if (detonated) return;
        SpellHelper.MoveDirectionP(this.transform, ref target, 0, 0, Time.deltaTime);
        shockTimer += Time.deltaTime;
        if (shockTimer >= 0.5f)
        {
            shockTimer = 0f;
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 2f, LayerMask.GetMask("Enemies"));
            for (int i = 0; i < hits.Length; i++)
            {
                hits[i].GetComponent<EnemyAI>()?.TakeDamage(damage, elem);
            }
        }
        duration -= Time.deltaTime;
        if (duration <= 0)
        {
            detonated = true;
            anim.SetBool("Died", true);
        }
    }
    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}