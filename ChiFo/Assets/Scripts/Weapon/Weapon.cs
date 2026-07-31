using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private float _fireRate;
    [SerializeField] private Projectile _prefabProjectile;
    [SerializeField] private int _capacityPool;
    private List<Projectile> _projectilesPool;
    private float _timeSinceLastShoot;
    void Awake()
    {
        _timeSinceLastShoot = _fireRate;
    }
    void Start()
    {
        CreatePool(_capacityPool);
    }
    void Update()
    {
        _timeSinceLastShoot = Mathf.Min(_timeSinceLastShoot + Time.deltaTime, _fireRate);
    }
    public void Shoot()
    {
        if(CanShoot(_timeSinceLastShoot, _fireRate))
        {
            _timeSinceLastShoot = 0;
            Projectile projectile = GetProjectileFromPool();
            projectile.Launch(transform.position, transform.up);
            projectile.gameObject.SetActive(true);
        }
    }
    private bool CanShoot(float timeSinceLastShoot, float fireRate)
    {
        return timeSinceLastShoot >= fireRate;
    }
    private void CreatePool(int capacity)
    {
        _projectilesPool = new(capacity);
        for(int i = 0; i < capacity; i++)
        {
            Projectile projectile = Instantiate<Projectile>(_prefabProjectile, this.transform);
            _projectilesPool.Add(projectile);
            projectile.gameObject.SetActive(false);
        }
    }
    private Projectile GetProjectileFromPool()
    {
        foreach(var i in _projectilesPool)
        {
            if(!i.gameObject.activeSelf)
            {
                return i;
            }
        }
        return null;
    }
}
