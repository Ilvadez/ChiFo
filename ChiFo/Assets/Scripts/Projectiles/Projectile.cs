using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private ProjectilesData _data;
    private float _currentLifeTime;
    private Rigidbody2D _rigidBody2D;
    private Vector2 _direction;
    private Vector2 _velocity;
    void Awake()
    {
        _rigidBody2D = GetComponent<Rigidbody2D>();
    }
    void OnEnable()
    {
        _currentLifeTime = _data.LifeTime;
    }
    void Update()
    {
        if(IsAliveTimeEnded(_currentLifeTime))
        {
            gameObject.SetActive(false);
            return;
        }
        UpdateLifeTime();
    }
    void FixedUpdate()
    {   
        Move();        
    }
    void OnDisable()
    {
        _rigidBody2D.linearVelocity = Vector2.zero;
        _rigidBody2D.angularVelocity = 0f;
    }
    public void Launch(Vector2 position, Vector2 direction)
    {
        _direction = direction;
        transform.position = position;
        UpdateVelocity(_direction, _data.Speed);
    }
    private void Move()
    {
        _rigidBody2D.MovePosition(_rigidBody2D.position + _velocity * Time.fixedDeltaTime);
    }
    private bool IsAliveTimeEnded(float currentLifeTime)
    {
        return currentLifeTime <= 0;
    }
    private void UpdateLifeTime()
    {
        _currentLifeTime -= Time.deltaTime;
    }
    private void UpdateVelocity(Vector2 direction, float speed)
    {
        _velocity = direction * speed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.CompareTag("Enemy"))
        {
            return;
        }
        if(collision.gameObject.TryGetComponent<IDamagable>(out IDamagable damagable))
        {
            damagable.TakeDamage(_data.Damage);
        }
        _currentLifeTime = 0f;
    }
}
