using UnityEngine;

public class SingleShotState : IState
{
    private EnemyController _controller;
    public SingleShotState(EnemyController controller)
    {
        _controller = controller;
    }
    public void Enter()
    {
    }
    public void Update()
    {
    }
    public void FixedUpdate()
    {
        _controller.Rotate.RotationWithConstSpeed(_controller.Player.position, -90f, 360 / _controller.SingleShotData.RotationTime);
        if(_controller.Rotate.IsLookAt(_controller.SingleShotData.AngleThreshold))
        {
            Object.Instantiate(_controller.SingleShotData.PrefabSingleShot, _controller.SingleShotData.FirePoint);
            _controller.SetCoolDown( _controller.SingleShotData.CoolDown);
            _controller.ChangeState(_controller.SelectionState);
        }
    }
    public void Exit()
    {
        
    }
}