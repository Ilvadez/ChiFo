using UnityEngine;
using DG.Tweening;

public class LaserAttackState : IState
{
    private EnemyController _controller;
    private BoxCollider2D _laserCollider;
    private float _timeUntilAttack;
    private float _attackDelay;
    private bool _attackStarted;
    public LaserAttackState(EnemyController controller)
    {
        _controller = controller;
        _laserCollider = _controller.LineRenderer.gameObject.GetComponent<BoxCollider2D>();
    }
    public void Enter()
    {
        _timeUntilAttack = _controller.LaserData.TimeToAttack;
        _attackDelay = _controller.LaserData.AttackDelay;
        _attackStarted = false;
    }

    public void Exit()
    {
        _controller.LineRenderer.enabled = false;
        _laserCollider.enabled = false;
    }

    public void FixedUpdate()
    {
        if (_timeUntilAttack > 0)
        {
            _timeUntilAttack = UpdateTime(_timeUntilAttack, 0f, _controller.LaserData.TimeToAttack);
            _controller.Rotate.RotationWithConstSpeed(_controller.Player.position, -90f, 360 / _controller.LaserData.RotationTime);
            return;
        }
        if(_attackDelay > 0)
        {
            _attackDelay = UpdateTime(_attackDelay, 0f, _controller.LaserData.AttackDelay);
            return;
        }
        if (!_attackStarted)
        {
            ActivateLaserCollider();
            ActivateLaser();
            FadeOutLaser(_controller.LaserData.LaserLifeTime);
            _attackStarted = true;
        }
    }

    public void Update()
    {
    }
    private float UpdateTime(float currentTime, float minTime, float maxTime)
    {
        return Mathf.Clamp(currentTime - Time.fixedDeltaTime, minTime, maxTime);
    }
    private void ActivateLaser()
    {
        _controller.LineRenderer.enabled = true;
        _controller.LineRenderer.useWorldSpace = false;
        _controller.LineRenderer.widthMultiplier = 1f;
        SetColor();
        SetPoints();
        _controller.LineRenderer.widthCurve = _controller.LaserData.WidthCurve;
    }
    private void SetPoints()
    {
        _controller.LineRenderer.positionCount = _controller.LaserData.PointsPosition.Length;
        Vector3[] points = new Vector3[_controller.LaserData.PointsPosition.Length];
        for (int i = 0; i < _controller.LaserData.PointsPosition.Length; i++)
        {
            Vector2 point = _controller.LaserData.PointsPosition[i];
            points[i] = point;
        }
        _controller.LineRenderer.SetPositions(points);
    }
    private void SetColor()
    {
        _controller.LineRenderer.startColor = _controller.LaserData.Color32;
        _controller.LineRenderer.endColor = _controller.LaserData.Color32;
    }
    private void ActivateLaserCollider()
    {
        Vector2[] points = {_controller.LaserData.PointsPosition[0], _controller.LaserData.PointsPosition[^1]};
        float height = Mathf.Abs(points[^1].y - points[0].y);
        _laserCollider.offset = new Vector2(0f, height / 2);
        _laserCollider.size = new Vector2(_controller.LaserData.Width, height);
        _laserCollider.enabled = true;
    }
    private void FadeOutLaser(float timeDuration)
    {
        Sequence sequence = DOTween.Sequence();
        Color32 color = _controller.LaserData.Color32;
        sequence.Join(DOTween.To(() => color.a, alpha =>
        {
            color.a = (byte)alpha;
            _controller.LineRenderer.startColor = color;
            _controller.LineRenderer.endColor = color;
        },
        0,
        timeDuration));

        sequence.Join(DOTween.To(() => _controller.LineRenderer.widthMultiplier,
        value => _controller.LineRenderer.widthMultiplier = value,
        0f,
        timeDuration
        ));
        sequence.OnComplete(
            () =>_controller.ChangeState(_controller.SelectionState)
        );
    }
}
