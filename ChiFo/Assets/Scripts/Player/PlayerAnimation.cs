using UnityEngine;
using DG.Tweening;
public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private float _timeFlashDuration;
    [SerializeField] private int _loopTime;
    [SerializeField] private Color32 _flashColor;
    private IDamagable _health;
    private Tween _hitFlash;
    private Sequence _hitFlashSuquence;
    private SpriteRenderer _spriteRenderer;
    private Color32 _startColor;

    void Awake()
    {
        _health = GetComponent<IDamagable>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _startColor = _spriteRenderer.color;
    }
    void OnEnasble()
    {
        _health.OnTakeDamage += HitFlash;
    }
    void OnDisable()
    {
        _health.OnTakeDamage -= HitFlash;
    }
    public void HitFlash()
    {

        _hitFlashSuquence?.Kill();

        _hitFlashSuquence = DOTween.Sequence().
        AppendCallback(() => _spriteRenderer.color = _flashColor).
        AppendInterval(_timeFlashDuration).
        AppendCallback(() => _spriteRenderer.color = _startColor).
        AppendInterval(_timeFlashDuration).
        SetLoops(_loopTime, LoopType.Restart);
    }
}
