using System.Collections.Generic;
using UnityEngine;
public class MovementAttackState : IState
{
    private EnemyController _controller;
    private MovementAttackStateData _data;
    private Vector2 _targetPosition;
    private Vector2 _direction;
    private bool _canMove;
    private bool _canRotate;
    private float _currentFireCooldown;
    public MovementAttackState(EnemyController enemyController)
    {
        _controller = enemyController;
        _data = _controller.MovementStateData;
    }
    public void Enter()
    {
        if (_data == null || _controller.AvailableMovementPositions.Length <= 1)
        {
            _controller.ChangeState(_controller.SelectionState);
            return;
        }
        List<Transform> availablePositions = GetAvailablePositions(_controller.AvailableMovementPositions, _controller.transform.position);
        if (availablePositions.Count == 0)
        {
            _controller.ChangeState(_controller.SelectionState);
            return;
        }
        int index = Random.Range(0, availablePositions.Count);
        _targetPosition = availablePositions[index].position;
        _canMove = false;
        _canRotate = true;
        _currentFireCooldown = 0f;
    }

    public void Exit()
    {
        _controller.Rigidbody2D.linearVelocity = Vector2.zero;
        _controller.Rigidbody2D.angularVelocity = 0;
    }

    public void FixedUpdate()
    {
        _direction = _controller.MyMath.FindDirection(_controller.transform.position, _targetPosition);
        Rotate();
        if (IsAtPlace(_direction, _data.StopDistance))
        {
            _controller.Rigidbody2D.MovePosition(_targetPosition);
            _controller.ChangeState(_controller.SelectionState);
        }
        Move();
        Shoot();
        _currentFireCooldown = Mathf.Max(_currentFireCooldown - Time.fixedDeltaTime, 0f);
    }

    public void Update()
    {
        if(!_controller.IsAlive)
        {
            _controller.ChangeState(_controller.SelectionState);
        }
    }
    private void Move()
    {
        if (_canMove)
        {
            Vector2 velocity = _direction.normalized * _data.MovementSpeed * Time.fixedDeltaTime;
            _controller.Rigidbody2D.MovePosition(_controller.Rigidbody2D.position + velocity);
        }
    }
    private void Rotate()
    {
        if (_canRotate)
        {
            _controller.Rotate.RotationWithConstSpeed(_targetPosition, -90f, 360 / _data.RotationTime);
            if (_controller.Rotate.IsLookAt(_data.AngleThreshold))
            {
                _canMove = true;
                _canRotate = false;
            }
        }
    }
    private List<Transform> GetAvailablePositions(Transform[] positions, Vector2 current)
    {
        List<Transform> result = new List<Transform>(positions.Length);
        foreach (var pos in positions)
        {
            if (Vector2.Distance(pos.position, current) > _data.StopDistance)
            {
                result.Add(pos);
            }
        }
        return result;
    }
    private void Shoot()
    {
        if (_currentFireCooldown <= 0 && _canMove)
        {
            for (int i = 0; i < _data.PositionBullets.Length; i++)
            {
                GameObject bullet = Object.Instantiate(_data.BulletPrefab, _controller.transform);
                bullet.transform.localPosition = _data.PositionBullets[i];
                bullet.transform.localRotation = Quaternion.Euler(0f, 0f, _data.RotationBullets[i]);
            }
            _controller.Audio.PlayOneShot(_data.AudioData.AudioClip, _data.AudioData.AudioVolume,
            _data.AudioData.AudioPitch);
            _currentFireCooldown = _data.FireRate;
        }
    }
    private bool IsAtPlace(Vector2 direction, float minDistanceThreshold) => direction.sqrMagnitude <= minDistanceThreshold * minDistanceThreshold;
}
