using UnityEngine;

public class AnimalController : MonoBehaviour
{
    [SerializeField] private float _animalSpeed;

    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();    
    }

    void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        if (_rb == null) return;

        _rb.position += _animalSpeed * Time.fixedDeltaTime * Vector3.back;
    }

    public void Destroy()
    {
        Destroy(gameObject);
    }
}
