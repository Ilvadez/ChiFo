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
    private LaserAnimation _laserAnimation;
    public LaserAttackState(EnemyController controller)
    {
        _controller = controller;
        _laserCollider = _controller.LineRenderer.gameObject.GetComponent<BoxCollider2D>();
        _laserAnimation = new LaserAnimation();
    }
    public void Enter()
    {
        _attackDelay = _controller.LaserData.AttackDelay;
        _isAttackStarted = false;
        _isSoundRealesePlay = false;
        _isSoundChargePlay = false;
        _state = LaserState.Charging;
        _laserAnimation.ShakeBody(_controller.Visual, _controller.LaserData.TimeToAttack, _controller.LaserData.MaxStrengthShake, () => _state = LaserState.Delaying);
    }

    public void Exit()
    {
        _laserAnimation.Stop();
        _controller.LineRenderer.enabled = false;
        _laserCollider.enabled = false;
    }

    public void FixedUpdate()
    {
        switch(_state)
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
    }
    private void HandleCharging()
    {
        _controller.Rotate.RotationWithConstSpeed(_controller.Player.position, -90f, 
        360 / _controller.LaserData.RotationTime);
        PlaySoundEffect(_controller.LaserData.SoundChargeLaser.AudioClip,
        _controller.LaserData.SoundChargeLaser.AudioVolume,
        _controller.LaserData.SoundChargeLaser.AudioPitch,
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
        if(_isAttackStarted)
        {
            return;
        }
        ActivateLaserCollider();
        ActivateLaser();
        PlaySoundEffect(_controller.LaserData.RealeseLaser.AudioClip,
        _controller.LaserData.RealeseLaser.AudioVolume,
        _controller.LaserData.RealeseLaser.AudioPitch,
        ref _isSoundRealesePlay);
        _laserAnimation.FadeOutLaser(_controller.LineRenderer, _laserCollider, _controller.LaserData.Color32,
        _controller.LaserData.LaserLifeTime, () => _state = LaserState.Finishing);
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
        Vector2[] points = {_controller.LaserData.PointsPosition[0],
        _controller.LaserData.PointsPosition[^1]};
        float height = Mathf.Abs(points[^1].y - points[0].y);
        _laserCollider.offset = new Vector2(0f, height / 2);
        _laserCollider.size = new Vector2(_controller.LaserData.Width, height);
        _laserCollider.enabled = true;
    }
    private void PlaySoundEffect(AudioClip clip, float volume, float pitch, ref bool isPlay)
    {
        if(!isPlay)
        {
            _controller.Audio.PlayOneShot(clip, volume, pitch);
            isPlay = true;
        }
    }
}