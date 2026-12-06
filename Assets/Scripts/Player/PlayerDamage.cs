using System;
using UnityEngine;

public class PlayerDamage : MonoBehaviour
{
    public void SlowPlayer(float moveSpeed)
    {
        
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("DamageHazard"))
        {
            // DamagePlayer(1);
            Destroy(gameObject);
            
        }
    }
}
