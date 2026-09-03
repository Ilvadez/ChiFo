using UnityEngine;

[CreateAssetMenu(menuName = "Data/ProjectileStat")]
public class ProjectilesData : ScriptableObject
{
    [SerializeField] private float _speed;
    [SerializeField] private float _lifeTime;
    [SerializeField] private int _damage;
    public int Damage => _damage;
    public float Speed => _speed;
    public float LifeTime => _lifeTime;
}