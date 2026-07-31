using UnityEngine;

[CreateAssetMenu(fileName = "PlayerMovementStats", menuName = "Data/PlayerStats")]
public class PlayerMovementStats : ScriptableObject
{
    [SerializeField] private float _rotationOffset;
    [SerializeField] private float _speed;
    public float Speed => _speed;
    public float RottationOffset => _rotationOffset;
}
