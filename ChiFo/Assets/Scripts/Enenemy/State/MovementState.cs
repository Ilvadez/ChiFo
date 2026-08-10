using System.Collections.Generic;
using UnityEngine;
public class MovementState : IState
{
    private EnemyController _controller;
    private Vector2 _targetPosition;
    private Vector2 _direction;
    private bool _canMove;
    private bool _canRotate;
    public MovementState(EnemyController enemyController)
    {
        _controller = enemyController;
    }
    public void Enter()
    {
        if(_controller.MovementStateData == null || _controller.AvailableMovementPositions.Length <= 1)
        {
            _controller.ChangeState(_controller.SelectionState);
            return;
        }
        List<Transform> availablePositions = GetAvailablePositions(_controller.AvailableMovementPositions, _controller.transform.position);
        if(availablePositions.Count == 0)
        {
            _controller.ChangeState(_controller.SelectionState);
            return;
        }
        int index = Random.Range(0, availablePositions.Count);
        _targetPosition = availablePositions[index].position;
        _canMove = false;
        _canRotate = true;
    }

    public void Exit()
    {
        _controller.Rigidbody2D.linearVelocity = Vector2.zero;
        _controller.Rigidbody2D.angularVelocity = 0;
    }

    public void FixedUpdate()
    {
        _direction = _targetPosition - (Vector2)_controller.transform.position;
        Rotate();
        if(IsAtPlace(_direction, _controller.MovementStateData.StopDistance))
        {
            _controller.Rigidbody2D.MovePosition(_targetPosition);
            _controller.ChangeState(_controller.SelectionState);
        }
        Move();
    }

    public void Update()
    {
        Debug.Log("I move");
    }
    private void Move()
    {   
        if(_canMove)
        {
            Vector2 velocity = _direction.normalized * _controller.MovementStateData.MovementSpeed * Time.fixedDeltaTime;
            _controller.Rigidbody2D.MovePosition(_controller.Rigidbody2D.position + velocity);
        }
    }
    private void Rotate()
    {
        if(_canRotate)
        {
            float targetAngle = FindAngle(_direction);
            float angle = Mathf.MoveTowardsAngle(_controller.Rigidbody2D.rotation, targetAngle, 360 / _controller.MovementStateData.RotationTime * Time.fixedDeltaTime);
            _controller.Rigidbody2D.MoveRotation(angle);
            float delta = Mathf.Abs(Mathf.DeltaAngle(_controller.Rigidbody2D.rotation, targetAngle));
            if(delta <= _controller.MovementStateData.AngleEpsilon)
            {
                _canMove = true;
                _canRotate = false;
            }
        }
    }
    private List<Transform> GetAvailablePositions(Transform[] positions, Vector2 current)
    {
        List<Transform> result = new List<Transform>(positions.Length);
        foreach(var pos in positions)
        {
            if(Vector2.Distance(pos.position, current) > _controller.MovementStateData.StopDistance)
            {
                result.Add(pos);
            }
        }
        return result;
    }
    private float FindAngle(Vector2 direction) => Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
    private bool IsAtPlace(Vector2 direction, float minDistanceThreshold) => direction.sqrMagnitude <= minDistanceThreshold * minDistanceThreshold;
}
