using UnityEngine;

public class FasterArrowController : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    [SerializeField] private float shotSpeed;
    private PlayerDamage _playerDamage;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _rigidbody.linearVelocity = -transform.right * shotSpeed;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _playerDamage = collision.gameObject.GetComponent<PlayerDamage>();
            _playerDamage.isDead = true;
        }
        Destroy(gameObject);

        // play sfx arrow hit
        FMODUnity.RuntimeManager.PlayOneShot(FMODUnity.RuntimeManager.PathToEventReference("event:/sfx/hazards/arrow_hit"));
    }
}