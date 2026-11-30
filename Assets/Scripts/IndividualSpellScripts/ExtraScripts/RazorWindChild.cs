using UnityEngine;
public class RazorWindChild : MonoBehaviour
{
    private float damage;
    private Vector2 velocity;
    private float speed = 13f;
    private float turnSpeed = 240f;
    private float arcDelay = 0.14f;
    private float lifeTime = 2.8f;
    private Transform target;
    private SpellsList.Element elem;
    public void Init(Vector2 initialDir, float dmg, SpellsList.Element element)
    {
        velocity = initialDir.normalized * speed;
        damage = dmg;
        target = FindWeakestEnemy(transform.position, 12f);
        elem = element;
    }
    void Update()
    {
        if (arcDelay > 0f)
        {
            arcDelay -= Time.deltaTime;
        }
        else
        {
            if (target == null)
            {
                target = FindWeakestEnemy(transform.position, 12f);
            }
            if (target != null)
            {
                turnSpeed += 420f * Time.deltaTime;
                Vector2 desiredDir = ((Vector2)target.position - (Vector2)transform.position).normalized;
                float currentAngle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
                float desiredAngle = Mathf.Atan2(desiredDir.y, desiredDir.x) * Mathf.Rad2Deg;
                float nextAngle = Mathf.MoveTowardsAngle(currentAngle, desiredAngle, turnSpeed * Time.deltaTime) * Mathf.Deg2Rad;
                velocity = new Vector2(Mathf.Cos(nextAngle), Mathf.Sin(nextAngle)) * speed;
                transform.rotation = Quaternion.Euler(0f, 0f, nextAngle * Mathf.Rad2Deg);
            }
        }
        SpellHelper.MoveDirectionP(transform, ref velocity, 0f, 0f, Time.deltaTime);
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(transform.position, 0.55f, LayerMask.GetMask("Enemies"));
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i].TryGetComponent(out EnemyAI ai))
            {
                ai.TakeDamage(damage, elem);
                SpellHelper.DetachAudio(transform);
                Destroy(gameObject);
                return;
            }
        }
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0f)
        {
            SpellHelper.DetachAudio(transform);
            Destroy(gameObject);
        }
    }
    private Transform FindWeakestEnemy(Vector2 origin, float radius)
    {
        Transform[] enemies = SpellHelper.FindEnemiesInRadius(origin, radius, LayerMask.GetMask("Enemies"));
        Transform weakest = null;
        float lowestHp = float.MaxValue;
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i].TryGetComponent(out EnemyAI ai))
            {
                if (ai.GetHealth() < lowestHp)
                {
                    lowestHp = ai.GetHealth();
                    weakest = enemies[i];
                }
            }
        }
        return weakest;
    }
}