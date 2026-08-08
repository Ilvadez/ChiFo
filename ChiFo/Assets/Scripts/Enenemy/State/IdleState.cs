using UnityEngine;
public class IdleState : IState
{
    private EnemyController _controller;
    public IdleState(EnemyController controller)
    {
        _controller = controller;
    }
    public void Enter()
    {
        
    }

    public void Exit()
    {
       
    }

    public void Update()
    {
        if(_controller.CurrentTimeSingleShot == 0)
        {
            _controller.ChangeState(_controller.SingleShootState);
        }
    }
    public void FixedUpdate()
    {
        
    }
}
