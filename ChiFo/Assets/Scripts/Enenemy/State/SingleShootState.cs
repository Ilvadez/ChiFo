using UnityEngine;

public class SingleShotState : IState
{
    private EnemyController _controller;
    private Vector2 _targetPos;
    public SingleShotState(EnemyController controller)
    {
        _controller = controller;
    }
    public void Enter()
    {
        _targetPos = _controller.Player.position;
    }
    public void Update()
    {
    }
    public void FixedUpdate()
    {
        if(!_controller.IsAlive)
        {
            _controller.ChangeState(_controller.SelectionState);
        }
        _controller.Rotate.RotationWithConstSpeed(_targetPos, -90f, 360 / _controller.SingleShotData.RotationTime);
        if (_controller.Rotate.IsLookAt(_controller.SingleShotData.AngleThreshold))
        {
            EnemyExplodeProjectile projectile = Object.Instantiate(_controller.SingleShotData.PrefabSingleShot, _controller.SingleShotData.FirePoint).GetComponent<EnemyExplodeProjectile>();
            projectile.SetAudio(_controller.Audio);
            _controller.SetCoolDown(_controller.SingleShotData.CoolDown);
            PlaySoundEffect();
            _controller.ChangeState(_controller.SelectionState);
        }
    }
    public void Exit()
    {

    }
    private void PlaySoundEffect()
    {
        _controller.Audio.PlayOneShot(_controller.SingleShotData.AudioData.AudioClip,
        _controller.SingleShotData.AudioData.AudioVolume,
        _controller.SingleShotData.AudioData.AudioPitch);
    }
}