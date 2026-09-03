using System.Collections.Generic;
using UnityEngine;

public class ObjectsPool
{
    private List<GameObject> _pool;
    private int _capacityPool;
    public ObjectsPool(int maxCapacity)
    {
        _capacityPool = maxCapacity;
    }

    public void CreatePool(GameObject prefabs, Transform parent)
    {
        _pool = new(_capacityPool);
        for (int i = 0; i < _capacityPool; i++)
        {
            GameObject projectile = Object.Instantiate(prefabs, parent);
            _pool.Add(projectile);
            projectile.SetActive(false);
        }
    }
    public GameObject GetProjectileFromPool()
    {
        foreach (var i in _pool)
        {
            if (!i.gameObject.activeSelf)
            {
                return i;
            }
        }
        return null;
    }
}