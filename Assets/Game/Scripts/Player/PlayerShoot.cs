using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [Header("Shoot Settings")]
    [SerializeField] private GameObject _foodPrefab;
    [SerializeField] private Transform _shootPosition;
    [SerializeField] private InputActionReference _shootAction;

    [Header("Audio Reference")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _shootAudio;

    private void OnEnable()
    {
        if (_shootAction != null)
        {
            _shootAction.action.Enable();   
        }
    }

    private void OnDisable()
    {
        if (_shootAction != null)
        {
            _shootAction.action.Disable();
        }
    }

    private void Update()
    {
        if (_shootAction.action.WasPressedThisFrame())
        {
            ShootFood();
        }
    }

    private void ShootFood()
    {
        if (_foodPrefab == null || _shootPosition == null) return;

        Instantiate(_foodPrefab, _shootPosition.position, _shootPosition.rotation);

        _audioSource.PlayOneShot(_shootAudio);
    }
}
