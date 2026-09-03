using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler)),
RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour, IKnockback
{
    [SerializeField] private PlayerMovementStats _playerMoveStats;
    private Vector2 _velocity;
    private PlayerInputHandler _input;
    private Rigidbody2D _rigidBody;
    private Camera _camera;
    private bool _isImpulse;
    private IEnumerator _knockbackImpulse;
    private void Awake()
    {
        _input = GetComponent<PlayerInputHandler>();
        _rigidBody = GetComponent<Rigidbody2D>();
        _camera = Camera.main;
        _isImpulse = false;
    }
    private void Update()
    {
        HandleVelocity();
    }
    private void FixedUpdate()
    {
        if(!_input.InputEnabled)
        {
            return;
        }
        MoveBody();
        RotateBody();
    }
    public void KnockBackForce(Vector2 force)
    {
        _isImpulse = true;
        _rigidBody.linearVelocity = Vector2.zero;
        _rigidBody.AddForce(force, ForceMode2D.Impulse);
        if (_knockbackImpulse != null)
        {
            StopCoroutine(_knockbackImpulse);
        }
        _knockbackImpulse = KnockOutCoroutine(0.2f);
        StartCoroutine(_knockbackImpulse);
    }
    IEnumerator KnockOutCoroutine(float seconds)
    {
        _isImpulse = true;
        yield return new WaitForSeconds(seconds);
        _isImpulse = false;
    }
    private void HandleVelocity()
    {
        _velocity = _input.MoveDirection * _playerMoveStats.Speed;
    }
    private void MoveBody()
    {
        if (!_isImpulse)
        {
            _rigidBody.MovePosition(_rigidBody.position + _velocity * Time.fixedDeltaTime);
        }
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
public interface IKnockback
{
    public void KnockBackForce(Vector2 force);
}