using UnityEngine;

public class ArrowController : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    [SerializeField] private float shotSpeed;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _rigidbody.linearVelocity = -transform.right * shotSpeed;
        Debug.Log(_rigidbody.linearVelocity);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
        }
        Destroy(gameObject, 0.5f);
    }
}
