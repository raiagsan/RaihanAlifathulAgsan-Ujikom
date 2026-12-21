using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _movementSpeed;
    [SerializeField] private InputActionReference _moveAction;

    private Rigidbody _playerRb;
    private float _moveAxis;

    void Awake()
    {
        _playerRb = GetComponent<Rigidbody>();   
    }

    private void Update()
    {
        _moveAxis = _moveAction.action.ReadValue<float>();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void OnEnable()
    {
        _moveAction.action.Enable();
    }


    private void OnDisable()
    {
        _moveAction.action.Disable();
    }


    private void Move()
    {
        Vector3 movement = _moveAxis * _movementSpeed * Time.fixedDeltaTime * Vector3.right;
        Vector3 newPosition = _playerRb.position + movement;

        _playerRb.MovePosition(newPosition);
    }
}
