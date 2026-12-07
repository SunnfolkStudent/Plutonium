using System;
using UnityEngine;
using System.Collections;

public class PlayerDamage : MonoBehaviour
{
    private float _stunDelay = 1.5f;
    public IEnumerator StunPlayer(bool slowed)
    {
        if (slowed)
        {
            yield return new WaitForSeconds(_stunDelay);
            slowed = false;
        }

    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("DamageHazard"))
        {
            Destroy(gameObject);
            Destroy(other.gameObject, 0.5f);
            
        }
    }
}
