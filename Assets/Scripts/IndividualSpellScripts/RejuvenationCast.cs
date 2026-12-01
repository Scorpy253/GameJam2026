using System.Buffers.Text;
using UnityEngine;
public class RejuvenationCast : MonoBehaviour, SpellInterface
{
    private Transform casterRef;
    private float healAmount;
    public void OnCasting(Vector3 aimDir, float finalDamage, Transform caster, SpellsList.Element element)
    {
        casterRef = caster;
        transform.rotation = Quaternion.identity;
        transform.position = caster.position;
        healAmount = finalDamage * 1.5f;
    }
    public void Heal()
    {
        PlayerInformation player = casterRef.GetComponent<PlayerInformation>();
        player.BaseHP += (int)healAmount;
        if(player.BaseHP > player.MaxHP)
        {
            player.BaseHP = player.MaxHP;
        }
        PlayerHUDUI.UpdateHealth(player.BaseHP, player.MaxHP);
    }
    void Update()
    {
        if (casterRef != null)
        {
            transform.position = new Vector3(casterRef.position.x, casterRef.position.y + 1, 0);
        }
    }
    void DestroyMe()
    {
        SpellHelper.DetachAudio(transform);
        Destroy(gameObject);
    }
}