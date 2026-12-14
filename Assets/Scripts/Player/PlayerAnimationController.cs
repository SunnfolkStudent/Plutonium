using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
   private Animator _animator;


   public void UpdateAnimation(bool dash, Vector2 moveDirection, bool isDead)
   {
      if (isDead) return;
      if (dash)
      {
         _animator.Play("Dash");
      }

      _animator.Play(moveDirection != Vector2.zero ? "Walk" :  "Idle");
   }
}
