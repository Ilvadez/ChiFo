using UnityEngine;

public class EnemyExplodeProjectile : MonoBehaviour
{
    private Rigidbody2D _rigidBody;
    private float _currentLifeTime;
    [SerializeField] private float Speed;
    [SerializeField] private float LifeTime;
    [SerializeField] private bool _isExplode;
    [SerializeField] private GameObject PrefabSmallProjectile;
    [SerializeField] private Transform[] PositionAfterExplode;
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
    private void Move()
    {
        _rigidBody.MovePosition(_rigidBody.position + (Vector2)transform.up * Speed * Time.fixedDeltaTime);
    }
    private void UpdateLifeTime()
    {
        if(_currentLifeTime > 0)
        {
            _currentLifeTime -= Time.deltaTime;
        }
    }
    private void Explode()
    {
        if(_currentLifeTime <= 0)
        {
            SpawnAfterExplode();
            Destroy(gameObject);
        }
    }
    private void SpawnAfterExplode()
    {
        if(!_isExplode)
        {
            return;
        }
        foreach(var i in PositionAfterExplode)
        {
            Instantiate(PrefabSmallProjectile, i.position, i.rotation);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player"))
        {
            return;
        }
        Destroy(gameObject);
    }
}
