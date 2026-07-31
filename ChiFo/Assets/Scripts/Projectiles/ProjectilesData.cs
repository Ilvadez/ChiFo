using UnityEngine;

[CreateAssetMenu(menuName = "Data/ProjectileStat")]
public class ProjectilesData: ScriptableObject
{
    [SerializeField] private float _speed;
    [SerializeField] private float _lifeTime;
    public float Speed => _speed;
    public float LifeTime => _lifeTime;
}