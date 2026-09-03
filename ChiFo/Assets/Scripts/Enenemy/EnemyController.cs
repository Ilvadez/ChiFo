using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private Transform _visual;
    
    [Header("Single Shot Data")]
    [SerializeField] private Transform _firePoint;
    public SingleShotData SingleShotData;
    public float CurrentTimeSingleShot { get; private set; } = 0f;

    [Header("Movement Data")]
    public MovementAttackStateData MovementStateData;
    public Transform[] AvailableMovementPositions;

    [Header("Lazer")]
    [SerializeField] private LineRenderer _line;
    public LineRenderer LineRenderer => _line;
    public Transform LaserPoint;
    public LaserData LaserData;

    [Header("Sound")]
    [SerializeField] private AudioSource _audioSource;
    public Audio Audio { get; private set; }

    [Header("Target")]
    public Transform Player;

    public MyMath MyMath { get; private set; }
    public Rotate Rotate { get; private set; }
    public Rigidbody2D Rigidbody2D { get; private set; }
    public bool IsAlive {get; private set;}
    public Transform Visual => _visual;

    private IState _currentState;
    public SelectionState SelectionState { get; private set; }
    public SingleShotState SingleShootState { get; private set; }
    public MovementAttackState MovementState { get; private set; }
    public LaserAttackState LaserAttack { get; private set; }
    void Awake()
    {
        MyMath = new();
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Rotate = new Rotate(Rigidbody2D, MyMath);
        SingleShootState = new SingleShotState(this);
        MovementState = new MovementAttackState(this);
        LaserAttack = new LaserAttackState(this);
        SelectionState = new SelectionState(this);
        Audio = new(_audioSource);
        SingleShotData.SetFirePoint(_firePoint);
        IsAlive = true;
    }
    void OnEnable()
    {
        GameTransitionController.OnGameStarted += OnPause;
        Health.OnDeath += ChangeAliveStatus;
    }
    void Update()
    {
        _currentState?.Update();
        UpdateSingleShotTime();
    }
    void FixedUpdate()
    {
        _currentState?.FixedUpdate();
    }
    void OnDisable()
    {
        GameTransitionController.OnGameStarted -= OnPause;
        Health.OnDeath -= ChangeAliveStatus;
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
    private void OnPause()
    {
        ChangeState(SelectionState);
    }
    private void UpdateSingleShotTime()
    {
        if (CurrentTimeSingleShot > 0)
        {
            CurrentTimeSingleShot = Mathf.Clamp(CurrentTimeSingleShot - Time.deltaTime, 0, 100f);
        }
    }
    private void ChangeAliveStatus(DeathType type)
    {
        if(type == DeathType.Enemy)
        {
            IsAlive = false;
        }
    }
}
