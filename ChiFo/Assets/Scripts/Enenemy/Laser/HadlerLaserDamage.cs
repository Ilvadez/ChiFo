using UnityEngine;

public class HadlerLaserDamage : MonoBehaviour
{
    [SerializeField] DamageData _laserDamage;
    [Range(0, 1)]
    [SerializeField] private float _knockMultiplyX;
    private LineRenderer _lineRenderer;
    private BoxCollider2D _collider;
    void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        _collider = GetComponent<BoxCollider2D>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }
        if (collision.gameObject.TryGetComponent<IDamagable>(out IDamagable damagable))
        {
            damagable.TakeDamage(_laserDamage.Damage);
            _collider.enabled = false;
        }
        if (collision.gameObject.TryGetComponent(out IKnockback knockback))
        {
            Vector3 position = transform.TransformPoint(_lineRenderer.GetPosition(0));
            Vector2 normal = (collision.transform.position - position).normalized;
            float x = normal.x;
            if (x < 0)
            {
                x = x - _knockMultiplyX;
            }
            else
            {
                x = x + _knockMultiplyX;
            }
            knockback.KnockBackForce(new Vector2(x, normal.y) * _laserDamage.KnockBackForce);
        }
    }
}
