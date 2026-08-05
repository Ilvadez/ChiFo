using UnityEngine;

public class SingleShotState : IState
{
    private EnemyController _controller;
    private Vector2 _targetPosition;
    private float _targetAngle;
    public SingleShotState(EnemyController controller)
    {
        _controller = controller;
    }
    public void Enter()
    {
        _targetPosition = _controller.Player.position;
    }
    public void Update()
    {
        Vector2 direction = FindDirection();
        _targetAngle = FindAngle(direction);
        if(Vector2.Dot(direction, _controller.transform.up) >= _controller.SingleShotData.Threshold)
        {
            Object.Instantiate(_controller.SingleShotData.PrefabSingleShot, _controller.SingleShotData.SingleShotPosition);
            _controller.SetCoolDown( _controller.SingleShotData.CoolDown);
            _controller.ChangeState(_controller.IdleState);
        }
    }
    public void FixedUpdate()
    {
        float angle = Mathf.MoveTowardsAngle(_controller.Rigidbody2D.rotation, _targetAngle, 360 / _controller.SingleShotData.RotationTime * Time.fixedDeltaTime);
        _controller.Rigidbody2D.MoveRotation(angle);
    }
    public void Exit()
    {
        
    }
    private float FindAngle(Vector2 direction) => Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
    private Vector2 FindDirection() => (_targetPosition - (Vector2)_controller.transform.position).normalized;
}