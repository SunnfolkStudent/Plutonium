using UnityEngine;

public class PlayerDash : MonoBehaviour
{ 
    [SerializeField] private float dashSpeed = 5f;
    public void Dash(Vector2 dashDirection, bool isDashing, Rigidbody2D rigidBody)
    {
        if (isDashing)
        {
            rigidBody.linearVelocity = dashSpeed * dashDirection; //will it work???? 

        }
    }
}
