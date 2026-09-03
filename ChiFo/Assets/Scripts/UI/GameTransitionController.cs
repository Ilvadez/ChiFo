using UnityEngine;
using System;
using DG.Tweening;
using TMPro;
public class GameTransitionController : MonoBehaviour
{
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private float _timeDuration;
    [SerializeField] private TextMeshProUGUI _endGameText;
    public static event Action OnGameStarted;

    void Awake()
    {
        StartGameTransition();
    }
    void OnEnable()
    {
        Health.OnDeath += EndGameTransition;
    }
    void OnDisable()
    {
        Health.OnDeath -= EndGameTransition;
    }
    private void StartGameTransition()
    {
        Tween tween = DOTween.To(() => 
        _canvasGroup.alpha,
        value => _canvasGroup.alpha = value,
        0f,
        _timeDuration);
        
        tween.OnComplete(() =>
        {
           OnGameStarted?.Invoke(); 
        });
    }
    private void EndGameTransition(DeathType type)
    {
        _endGameText.gameObject.SetActive(true);
        if(type == DeathType.Player)
        {
            _endGameText.text = $"You lose";
        }
        else
        {
            _endGameText.text = $"You win";
        };
        Tween tween = DOTween.To(() => 
        _canvasGroup.alpha,
        value => _canvasGroup.alpha = value,
        1.1f,
        _timeDuration);
        tween.OnComplete(() => Time.timeScale = 0f);
    }
}