using UnityEngine;
using DG.Tweening;
using System;

public class LaserAnimation
{
    private Tween _shakeTween;
    private Sequence _fadeOutLaserSequence;
    public void ShakeBody(Transform visual, float timeDuration, float maxStrengthShake, Action onCompleteCallback)
    {
        _shakeTween?.Kill();
        Vector2 startPos = visual.localPosition;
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
            visual.localPosition = startPos + offset;
        }
        ).
        OnComplete(() =>
        {
            visual.localPosition = startPos;
            onCompleteCallback?.Invoke();
        });
    }
    public void FadeOutLaser(LineRenderer lineRenderer, BoxCollider2D collider, Color32 color32, float timeDuration, Action onCompleteCallback)
    {
        _fadeOutLaserSequence?.Kill();
        _fadeOutLaserSequence = DOTween.Sequence();
        Color32 color = color32;
        _fadeOutLaserSequence.Join(DOTween.To(
            () => color.a,
            alpha =>
            {
                color.a = (byte)alpha;
                lineRenderer.startColor = color;
                lineRenderer.endColor = color;
            },
            0,
            timeDuration));

        float size = collider.size.x;
        _fadeOutLaserSequence.Join(DOTween.To(
            () => collider.size.x,
            value =>
            {
                size = value;
                collider.size = new Vector2(size, collider.size.y);
            },
            0,
            timeDuration));

        _fadeOutLaserSequence.Join(DOTween.To(
            () => lineRenderer.widthMultiplier,
            value => lineRenderer.widthMultiplier = value,
            0f,
            timeDuration));

        _fadeOutLaserSequence.OnComplete(() =>
        {
            onCompleteCallback?.Invoke();
        });
    }
    public void Stop()
    {
        _fadeOutLaserSequence?.Kill();
        _shakeTween?.Kill();
    }
}