using UnityEngine;

public class LaserAttackState : IState
{
    private EnemyController _controller;
    private BoxCollider2D _laserCollider;
    private float _attackDelay;
    private bool _isAttackStarted;
    private bool _isSoundRealesePlay;
    private bool _isSoundChargePlay;
    private LaserState _state;
    private LaserData _data;
    private LaserAnimation _laserAnimation;
    public LaserAttackState(EnemyController controller)
    {
        _controller = controller;
        _laserCollider = _controller.LineRenderer.gameObject.GetComponent<BoxCollider2D>();
        _laserAnimation = new LaserAnimation(_controller.LineRenderer, _laserCollider);
    }
    public void Enter()
    {
        _data = _controller.LaserData;
        _attackDelay = _data.AttackDelay;
        _isAttackStarted = false;
        _isSoundRealesePlay = false;
        _isSoundChargePlay = false;
        _state = LaserState.Charging;
        _laserAnimation.ShakeBody(_controller.Visual, _data.TimeToAttack, _data.MaxStrengthShake, () => _state = LaserState.Delaying);
        _laserAnimation.ChargeCircleAnimation(_data.ChargedCircle, _data.RadiusCircle, _data.TimeToAttack + _data.AttackDelay, 0.1f);
    }

    public void Exit()
    {
        _laserAnimation.Stop();
        _controller.LineRenderer.enabled = false;
        _laserCollider.enabled = false;
    }

    public void FixedUpdate()
    {
        switch (_state)
        {
            case LaserState.Charging:
                HandleCharging();
                break;
            case LaserState.Delaying:
                HandleDelay();
                break;
            case LaserState.Attacking:
                HandleLaserAttack();
                break;
            case LaserState.Finishing:
                _controller.ChangeState(_controller.SelectionState);
                break;
        }
    }
    public void Update()
    {
        if(!_controller.IsAlive)
        {
            _controller.ChangeState(_controller.SelectionState);
        }
    }
    private void HandleCharging()
    {
        _controller.Rotate.RotationWithConstSpeed(_controller.Player.position, -90f,
        360 / _data.RotationTime);
        PlaySoundEffect(_data.SoundChargeLaser.AudioClip,
        _data.SoundChargeLaser.AudioVolume,
        _data.SoundChargeLaser.AudioPitch,
        ref _isSoundChargePlay);
    }
    private void HandleDelay()
    {
        _attackDelay = UpdateTime(_attackDelay, 0f);
        if (_attackDelay <= 0)
        {
            _state = LaserState.Attacking;
        }
    }
    private void HandleLaserAttack()
    {
        if (_isAttackStarted)
        {
            return;
        }
        ActivateLaserCollider();
        ActivateLaser();
        PlaySoundEffect(_data.RealeseLaser.AudioClip,
        _data.RealeseLaser.AudioVolume,
       _data.RealeseLaser.AudioPitch,
        ref _isSoundRealesePlay);
        _laserAnimation.FadeOutLaser(_data.Color32,
        _data.LaserLifeTime, () => _state = LaserState.Finishing);
        _isAttackStarted = true;
    }
    private float UpdateTime(float currentTime, float minTime)
    {
        return Mathf.Max(currentTime - Time.fixedDeltaTime, minTime);
    }
    private void ActivateLaser()
    {
        _controller.LineRenderer.enabled = true;
        _controller.LineRenderer.useWorldSpace = false;
        _controller.LineRenderer.widthMultiplier = 1f;
        SetColor();
        SetPoints();
        _controller.LineRenderer.widthCurve = _data.WidthCurve;
    }
    private void SetPoints()
    {
        _controller.LineRenderer.positionCount = _data.PointsPosition.Length;
        Vector3[] points = new Vector3[_data.PointsPosition.Length];
        for (int i = 0; i < _data.PointsPosition.Length; i++)
        {
            Vector2 point = _data.PointsPosition[i];
            points[i] = point;
        }
        _controller.LineRenderer.SetPositions(points);
    }
    private void SetColor()
    {
        _controller.LineRenderer.startColor = _data.Color32;
        _controller.LineRenderer.endColor = _data.Color32;
    }
    private void ActivateLaserCollider()
    {
        Vector2[] points = {_data.PointsPosition[0],
        _data.PointsPosition[^1]};
        float height = Mathf.Abs(points[^1].y - points[0].y);
        _laserCollider.offset = new Vector2(0f, height / 2);
        _laserCollider.size = new Vector2(_data.Width, height);
        _laserCollider.enabled = true;
    }
    private void PlaySoundEffect(AudioClip clip, float volume, float pitch, ref bool isPlay)
    {
        if (!isPlay)
        {
            _controller.Audio.PlayOneShot(clip, volume, pitch);
            isPlay = true;
        }
    }
}