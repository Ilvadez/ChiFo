using UnityEngine;

public class EnemyBodyDamage : MonoBehaviour
{
    [SerializeField] private DamageData _damage;
    [SerializeField] private int _knockBackForce;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(!collision.collider.CompareTag("Player"))
        {
            return;
        }
        if(collision.gameObject.TryGetComponent(out IDamagable damagable))
        {
            damagable.TakeDamage(_damage.Damage);
        }
        Vector2 normal = collision.transform.position - transform.position;
        if(collision.gameObject.TryGetComponent(out IKnockback knockback))
        {
            knockback.KnockBackForce(normal * _knockBackForce);
        }
    }
}
