using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler)),
RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerMovementStats _playerMoveStats;
    private Vector2 _velocity;
    private PlayerInputHandler _input;
    private Rigidbody2D _rigidBody;
    private Camera _camera;
    private void Awake()
    {
        _input = GetComponent<PlayerInputHandler>();
        _rigidBody = GetComponent<Rigidbody2D>();
        _camera = Camera.main;
    }
    private void Update()
    {
        HandleVelocity();
    }
    private void FixedUpdate()
    {
        MoveBody();
        RotateBody();
    }
    private void HandleVelocity()
    {
        _velocity = _input.MoveDirection * _playerMoveStats.Speed;
    }
    private void MoveBody()
    {
        _rigidBody.MovePosition(_rigidBody.position + _velocity * Time.fixedDeltaTime);
    }
    private void RotateBody()
    {
        Vector2 mousePosition = _camera.ScreenToWorldPoint(_input.MousePosition);
        Vector2 direction = GetDirection(_rigidBody.position, mousePosition);
        float rotation = GetAngle(direction) - _playerMoveStats.RottationOffset;
        _rigidBody.MoveRotation(rotation);
    }
    private Vector2 GetDirection(Vector2 a, Vector2 b)
    {
        return b - a;
    }
    private float GetAngle(Vector2 direction)
    {
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }
}
