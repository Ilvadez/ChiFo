using UnityEngine;
using DG.Tweening;
using System;

public class LaserAnimation
{
    private LineRenderer _lineRenderer;
    private BoxCollider2D _collider;
    private Transform _circleCharge;
    private Tween _shakeTween;
    private Sequence _fadeOutLaserSequence;

    public LaserAnimation(LineRenderer lineRenderer, BoxCollider2D boxCollider2D)
    {
        _lineRenderer = lineRenderer;
        _collider = boxCollider2D;
    }

    public void ShakeBody(Transform shakedBody, float timeDuration, float maxStrengthShake, Action onCompleteCallback)
    {
        _shakeTween?.Kill();
        Vector2 startPos = shakedBody.localPosition;
        float shakeStrength = 0;
        _shakeTween = DOTween.To(
        () => shakeStrength,
        value => shakeStrength = value,
        maxStrengthShake,
        timeDuration
        ).SetEase(Ease.InQuad).
        OnUpdate(() =>
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * shakeStrength;
            shakedBody.localPosition = startPos + offset;
        }
        ).
        OnComplete(() =>
        {
            shakedBody.localPosition = startPos;
            onCompleteCallback?.Invoke();
        });
    }
    public void FadeOutLaser(Color32 color32, float timeDuration, Action onCompleteCallback)
    {
        _fadeOutLaserSequence?.Kill();
        _fadeOutLaserSequence = DOTween.Sequence();
        Color32 color = color32;
        _fadeOutLaserSequence.Join(DOTween.To(
            () => color.a,
            alpha =>
            {
                color.a = (byte)alpha;
                _lineRenderer.startColor = color;
                _lineRenderer.endColor = color;
            },
            0,
            timeDuration));

        float size = _collider.size.x;
        _fadeOutLaserSequence.Join(DOTween.To(
            () => _collider.size.x,
            value =>
            {
                size = value;
                _collider.size = new Vector2(size, _collider.size.y);
            },
            0,
            timeDuration));

        _fadeOutLaserSequence.Join(DOTween.To(
            () => _lineRenderer.widthMultiplier,
            value => _lineRenderer.widthMultiplier = value,
            0f,
            timeDuration));
        _fadeOutLaserSequence.OnComplete(() =>
        {
            onCompleteCallback?.Invoke();
        });
    }
    public void ChargeCircleAnimation(Transform chargedCircle, Vector3 endValue, float chargeTimeDuration, float disableTime)
    {
        if (_circleCharge == null)
        {
            _circleCharge = UnityEngine.Object.Instantiate(chargedCircle, _lineRenderer.gameObject.transform);
            _circleCharge.localPosition = Vector3.zero;
        }
        _circleCharge.gameObject.SetActive(true);
        Vector3 startScale = _circleCharge.localScale;
        Sequence sequence = DOTween.Sequence();
        sequence.Append(_circleCharge.DOScale(endValue, chargeTimeDuration));
        sequence.Append(_circleCharge.DOScale(Vector3.zero, disableTime));
        sequence.OnComplete(() =>
        {
            _circleCharge.gameObject.SetActive(false);
            _circleCharge.localScale = startScale;
        });
    }
    public void Stop()
    {
        _fadeOutLaserSequence?.Kill();
        _shakeTween?.Kill();
    }
}