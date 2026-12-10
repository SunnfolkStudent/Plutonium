using UnityEngine;

public class FlyExplosion : MonoBehaviour
{
    private float _explosionRange;
    private Collider2D _collider;
    
    //when explosion, if player.distance < _explosionrange
    //player dies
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

    private void Explosion()
    {
        //if player.distance < _explosionRange (player dies)
        _explosionRange = 1f;
        _collider.enabled = true;

    }
}
