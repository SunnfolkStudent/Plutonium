using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    
    private Transform _transform;
    private Rigidbody2D _rigidbody;

    private void Start()
    {
        _transform = GetComponent<Transform>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    public void UpdateMovement(Vector2 moveDirection)
    {
        _rigidbody.linearVelocity = moveDirection * _moveSpeed;
        
        if (moveDirection != Vector2.zero)
        {
            _transform.localScale = new Vector2(Mathf.Sign(moveDirection.x), _transform.localScale.y);
        }
    }
}
