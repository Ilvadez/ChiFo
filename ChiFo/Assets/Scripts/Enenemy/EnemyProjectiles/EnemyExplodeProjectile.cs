using UnityEngine;

public class EnemyExplodeProjectile : MonoBehaviour
{
    private Rigidbody2D _rigidBody;
    private float _currentLifeTime;
    [SerializeField] DamageData _damageData;
    [SerializeField] private float Speed;
    [SerializeField] private float LifeTime;
    [SerializeField] private bool _isExplode;
    [SerializeField] private GameObject PrefabSmallProjectile;
    [SerializeField] private Transform[] PositionAfterExplode;
    [Header("Sound")]
    private Audio _audio;
    [SerializeField] private AudioData _audioData;
    void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
        _currentLifeTime = LifeTime;
    }
    void Update()
    {

        UpdateLifeTime();
        Explode();
    }
    void FixedUpdate()
    {
        Move();
    }
    public void SetAudio(Audio enemyAudio)
    {
        _audio = enemyAudio;
    }
    private void Move()
    {
        _rigidBody.MovePosition(_rigidBody.position + (Vector2)transform.up * Speed * Time.fixedDeltaTime);
    }
    private void UpdateLifeTime()
    {
        if (_currentLifeTime > 0)
        {
            _currentLifeTime -= Time.deltaTime;
        }
    }
    private void Explode()
    {
        if (_currentLifeTime <= 0)
        {
            if (_audio != null)
            {
                _audio.PlayOneShot(_audioData.AudioClip, _audioData.AudioVolume, _audioData.AudioPitch);
            }
            SpawnAfterExplode();
            Destroy(gameObject);
        }
    }
    private void SpawnAfterExplode()
    {
        if (!_isExplode)
        {
            return;
        }
        foreach (var i in PositionAfterExplode)
        {
            Instantiate(PrefabSmallProjectile, i.position, i.rotation);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }
        if (collision.gameObject.TryGetComponent(out IDamagable damage))
        {
            damage.TakeDamage(_damageData.Damage);
        }
        if (collision.gameObject.TryGetComponent(out IKnockback knockback))
        {
            Vector2 normal = collision.transform.position - transform.position;
            knockback.KnockBackForce(normal.normalized * _damageData.KnockBackForce);
        }
        Destroy(gameObject);
    }
}
