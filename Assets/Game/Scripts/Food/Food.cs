using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Food : MonoBehaviour
{
    [SerializeField, Min(1f)] private float _foodSpeed;
    [SerializeField] private float _foodLifetime;

    private Rigidbody _rb;
    private AnimalController _animal;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();    
    }

    private void Start()
    {
        DestroyFood();    
    }

    private void FixedUpdate()
    {
        if (_rb == null) return;

        _rb.position += _foodSpeed * Time.fixedDeltaTime * Vector3.forward;
    }

    private void OnTriggerEnter(Collider other)
    {
        _animal = other.GetComponentInParent<AnimalController>();
        
        if (_animal == null)
        {
            Debug.LogWarning("[Food] Cannot found AnimalController component");
        }

        _animal.Destroy();
    }

    private void DestroyFood()
    {
        Destroy(gameObject, _foodLifetime);
    }
}
