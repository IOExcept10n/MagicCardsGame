using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement
{
    public class CharacterAnimationController : MonoBehaviour
    {
        [Tooltip("Needed for physical-based animation, like rotating player towards movement direction.")]
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private Animator animator;
        [SerializeField] private MovementComponent movement;

        private void FixedUpdate()
        {
            if (rb == null)
            {
                Debug.LogWarning("RigidBody is not set. Skipping rotation.");
                return;
            }

            Vector2 direction = new(Mathf.Sign(animator.transform.localScale.x), 0);

            if (!movement.IsMoving)
            {
                animator.SetBool("Running", false);
                return;
            }

            animator.SetBool("Running", true);

            if (movement.HorizontalDirection < 0)
                direction = Vector2.left;
            else if (movement.HorizontalDirection > 0)
                direction = Vector2.right;

            // Needed to keep Y component.
            direction += Vector2.up;

            var scale = animator.transform.localScale;
            scale.x = Mathf.Sign(direction.x) * Mathf.Abs(scale.x);
            animator.transform.localScale = scale;
        }
    }
}
