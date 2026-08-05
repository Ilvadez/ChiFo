using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public SingleShotData SingleShotData;
    public Transform Player;
    public Rigidbody2D Rigidbody2D {get; private set;}
    private IState _currentState;

    public IdleState IdleState {get; private set;}
    public SingleShotState SingleShootState {get; private set;}
    public float CurrentTimeSingleShot{get; private set;} = 0f;

    void Awake()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        IdleState = new IdleState(this);
        SingleShootState = new SingleShotState(this); 
        ChangeState(IdleState);
    }

    void Update()
    {
        _currentState?.Update();
        UpdateSingleShotTime();
    }
    void FixedUpdate()
    {
        _currentState.FixedUpdate();
    }
    public void ChangeState(IState nextState)
    {
        _currentState?.Exit();
        _currentState = nextState;
        _currentState?.Enter();
    }
    public void SetCoolDown(float coolDown)
    {
        CurrentTimeSingleShot = coolDown;
    }
    private void UpdateSingleShotTime()
    {
        if(CurrentTimeSingleShot > 0)
        {
            CurrentTimeSingleShot = Mathf.Clamp(CurrentTimeSingleShot - Time.deltaTime, 0, 100f);
        }
    }
}
