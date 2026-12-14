using Inventory;
using UnityEngine;

public class FlyExplosion : MonoBehaviour
{
    private Collider2D _collider;
    private ItemPickup _itemPickup;
    private Animator _animator;
    
    private void Awake()
    {
        _itemPickup = GetComponent<ItemPickup>();
        _animator = GetComponent<Animator>();
    }
    private void Start()
    {
        Collider2D[] colliders = GetComponents<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            if (col.isTrigger)
            {
                _collider = col;
                break;
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Hazard"))
        {
            if(_itemPickup._stopped || _itemPickup._isThrown)
            {
                _animator.SetTrigger("boom");

                // sfx fly explosion
                MusicHandler.PlaySFXFromPath("event:/sfx/hazards/fire_fly");
            }
        }
    }

    private void Explosion()
    {
        _collider.enabled = true;

    }
}
