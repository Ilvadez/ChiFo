using UnityEditor.ShaderGraph.Internal;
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
        _targetAngle = FindAngleToTarget(direction);
        float angleDifference = Mathf.Abs(Mathf.DeltaAngle(_controller.Rigidbody2D.rotation, _targetAngle));
        if(angleDifference <= _controller.SingleShotData.AngleThreshold)
        {
            Object.Instantiate(_controller.SingleShotData.PrefabSingleShot, _controller.SingleShotData.FirePoint);
            _controller.SetCoolDown( _controller.SingleShotData.CoolDown);
            _controller.ChangeState(_controller.SelectionState);
        }
        Debug.Log("I shoot");
    }
    public void FixedUpdate()
    {
        Rotate();
    }
    public void Exit()
    {
        
    }
    private void Rotate()
    {
        float angle = Mathf.MoveTowardsAngle(_controller.Rigidbody2D.rotation, _targetAngle, 360 / _controller.SingleShotData.RotationTime * Time.fixedDeltaTime);
        _controller.Rigidbody2D.MoveRotation(angle);
    }
    private float FindAngleToTarget(Vector2 direction) => Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
    private Vector2 FindDirection() => (_targetPosition - (Vector2)_controller.transform.position).normalized;
}