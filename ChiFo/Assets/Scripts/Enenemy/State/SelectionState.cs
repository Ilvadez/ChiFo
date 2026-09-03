using System.Collections.Generic;
using UnityEngine;
public class SelectionState : IState
{
    private EnemyController _controller;
    private Dictionary<IState, int> _statesWeigth = new(4);
    public SelectionState(EnemyController controller)
    {
        _controller = controller;
        _statesWeigth.Add(_controller.MovementState, _controller.MovementStateData.ActionWeight);
        _statesWeigth.Add(_controller.SingleShootState, _controller.SingleShotData.ActionWeight);
        _statesWeigth.Add(_controller.LaserAttack, _controller.LaserData.ActionWeight);
    }
    public void Enter()
    {
        if(!_controller.IsAlive)
        {
            return;
        }
        CheckAvailableSingleShot();
        UpdateWeight();
    }
    public void Exit()
    {

    }
    public void Update()
    {
    }
    public void FixedUpdate()
    {

    }
    private void CheckAvailableSingleShot()
    {
        if (_controller.CurrentTimeSingleShot > 0)
        {
            _statesWeigth[_controller.SingleShootState] = 0;
        }
        else
        {
            _statesWeigth[_controller.SingleShootState] = _controller.SingleShotData.ActionWeight;
        }
    }
    private void UpdateWeight()
    {
        int weight = GetActionsWeight();
        int random = Random.Range(0, weight);
        int currentSum = 0;
        foreach (var i in _statesWeigth)
        {
            currentSum += i.Value;
            if (random < currentSum)
            {
                _controller.ChangeState(i.Key);
                break;
            }
        }
    }
    private int GetActionsWeight()
    {
        int weight = 0;
        foreach (var i in _statesWeigth)
        {
            weight += i.Value;
        }
        return weight;
    }
}
