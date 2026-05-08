using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Pusher : MonoBehaviour
{
    [SerializeField] private float _forceValue = 5f;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Push()
    {
        _rigidbody.AddForce(transform.forward * _forceValue, ForceMode.Impulse);
    }
}
