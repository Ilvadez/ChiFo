using UnityEngine;

public class HadlerLaserDamage : MonoBehaviour
{
    [SerializeField] DamageData _laserDamage;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player"))
        {
            return;
        }
        if(collision.gameObject.TryGetComponent<IDamagable>(out IDamagable damagable))
        {
            damagable.TakeDamage(_laserDamage.Damage);
        }
    }
}
