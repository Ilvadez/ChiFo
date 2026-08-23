using UnityEngine;
using DG.Tweening;

public class LaserAttackState : IState
{
    private EnemyController _controller;
    private BoxCollider2D _laserCollider;
    private float _attackDelay;
    private bool _attackStarted;
    private LaserState _condition;
    private Sequence fadeOutLaserSequence;
    private Tween shakeTween;
    public LaserAttackState(EnemyController controller)
    {
        _controller = controller;
        _laserCollider = _controller.LineRenderer.gameObject.GetComponent<BoxCollider2D>();
    }
    public void Enter()
    {
        _attackDelay = _controller.LaserData.AttackDelay;
        _attackStarted = false;
        _condition = LaserState.IsCharge;
        ShakeBody(_controller.LaserData.TimeToAttack);
    }

    public void Exit()
    {
        _controller.LineRenderer.enabled = false;
        _laserCollider.enabled = false;
        fadeOutLaserSequence.Kill();
        shakeTween.Kill();
    }

    public void FixedUpdate()
    {
        if(_condition == LaserState.IsCharge)
        {
            _controller.Rotate.RotationWithConstSpeed(_controller.Player.position, -90f, 360 / _controller.LaserData.RotationTime);
            return;
        }
        if(_condition == LaserState.IsDelay)
        {
            if(_attackDelay <= 0)
            {
                _condition = LaserState.IsAttack;
            }
            _attackDelay = UpdateTime(_attackDelay, 0f, _controller.LaserData.AttackDelay);
            return;
        }
        if (!_attackStarted && _condition == LaserState.IsAttack)
        {
            ActivateLaserCollider();
            ActivateLaser();
            PlaySoundEffect();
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
        fadeOutLaserSequence = DOTween.Sequence();
        Color32 color = _controller.LaserData.Color32;
        fadeOutLaserSequence.Join(DOTween.To(() => color.a, alpha =>
        {
            color.a = (byte)alpha;
            _controller.LineRenderer.startColor = color;
            _controller.LineRenderer.endColor = color;
        },
        0,
        timeDuration));

        fadeOutLaserSequence.Join(DOTween.To(() => _controller.LineRenderer.widthMultiplier,
        value => _controller.LineRenderer.widthMultiplier = value,
        0f,
        timeDuration
        ));
        fadeOutLaserSequence.OnComplete(
            () =>_controller.ChangeState(_controller.SelectionState)
        );
    }
    private void ShakeBody(float timeDuration)
    {
        Vector2 startPos = _controller.Visual.localPosition;
        float shakeStrength = 0;
        shakeTween = DOTween.To(
        () => shakeStrength,
        value => shakeStrength = value,
        _controller.LaserData.MaxStrengthShake,
        timeDuration
        ).SetEase(Ease.InQuad).
        OnUpdate(() =>
        {
            Vector2 offset = Random.insideUnitCircle * shakeStrength;
            _controller.Visual.localPosition = startPos + offset;
        }
        ).
        OnComplete(() =>
        {
            _controller.Visual.localPosition = startPos;
            _condition = LaserState.IsDelay;
        });
    }
    private void PlaySoundEffect()
    {
        _controller.Audio.PlayOneShot(_controller.LaserData.AudioData.AudioClip, _controller.LaserData.AudioData.AudioVolume,
        _controller.LaserData.AudioData.AudioPitch);
    }
}

public enum LaserState
{
    IsCharge,
    IsDelay,
    IsAttack
}