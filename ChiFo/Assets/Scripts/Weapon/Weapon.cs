using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    // [SerializeField] private float _fireRate;
    [SerializeField] private WeaponData _data;
    [SerializeField] private Projectile _prefabProjectile;
    // [SerializeField] private int _capacityPool;
    private float _timeSinceLastShoot;
    private ObjectsPool _projectilePool;
    void Awake()
    {
        _timeSinceLastShoot = _data.FireRate;
        _projectilePool = new ObjectsPool(_data.MaxCapacityPool);
    }
    void Start()
    {
        _projectilePool.CreatePool(_prefabProjectile.gameObject, this.transform);
    }
    void Update()
    {
        _timeSinceLastShoot = Mathf.Min(_timeSinceLastShoot + Time.deltaTime, _data.FireRate);
    }
    public void Shoot()
    {
        if(CanShoot(_timeSinceLastShoot, _data.FireRate))
        {
            _timeSinceLastShoot = 0;
            Projectile projectile = _projectilePool.GetProjectileFromPool().GetComponent<Projectile>();
            projectile.Launch(transform.position, transform.up);
            projectile.gameObject.SetActive(true);
        }
    }
    private bool CanShoot(float timeSinceLastShoot, float fireRate)
    {
        return timeSinceLastShoot >= fireRate;
    }
}
