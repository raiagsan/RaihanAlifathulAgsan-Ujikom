using UnityEngine;

public class AnimalController : MonoBehaviour
{
    [SerializeField] private float _animalSpeed;
    [SerializeField] private Transform _destroyArea;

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

        if (_rb.position.z == _destroyArea.position.z)
        {
            Destroy(gameObject);
        }
    }

    public void Destroy()
    {
        Destroy(gameObject);
    }
}
