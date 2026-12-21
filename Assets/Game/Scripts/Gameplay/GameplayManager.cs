using TMPro;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _timerText;

    [SerializeField] private AudioSource _audioSource;

    private float _maxTimer;
    private float _initialScore;
    private float _timeDecrease;

    private void Awake() 
    {
        if (_scoreText == null || _timerText == null)
        {
            Debug.LogError("[GameManager] Required components are missing", this);
            return;
        }

        _initialScore = 0f;
        _maxTimer = 60f;
    }

    private void Start()
    {
        PlaySFX();
    }

    private void Update() 
    {
        ReduceTimer();
    }

    private void ReduceTimer()
    {
        float countdown = 0f;
        countdown += Time.deltaTime;
        
        if (countdown == 1f)
        {
            _maxTimer -= countdown;
            Debug.Log($"Timer: {_maxTimer}");
        }
    }

    private void PlaySFX()
    {
        if (_audioSource == null) return;

        _audioSource.Play();
    }
}

