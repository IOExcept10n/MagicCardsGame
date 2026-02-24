using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement
{
    public class GroundChecker2D : MonoBehaviour
    {
        [SerializeField] private Collider2D characterCollider;
        [SerializeField] private LayerMask groundMask;

        [Header("Check settings")]
        [SerializeField] private float extraHeight = 0.05f;

        public bool IsGrounded => CheckGrounded();

        private bool CheckGrounded()
        {
            if (characterCollider == null)
                return false;

            Bounds bounds = characterCollider.bounds;

            Vector2 boxCenter = new Vector2(
                bounds.center.x,
                bounds.min.y - extraHeight * 0.5f
            );

            Vector2 boxSize = new Vector2(
                bounds.size.x * 0.9f,
                extraHeight
            );

            return Physics2D.OverlapBox(
                boxCenter,
                boxSize,
                0f,
                groundMask
            );
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (characterCollider == null)
                return;

            Bounds bounds = characterCollider.bounds;

            Gizmos.color = Color.green;

            Vector2 boxCenter = new Vector2(
                bounds.center.x,
                bounds.min.y - extraHeight * 0.5f
            );

            Vector2 boxSize = new Vector2(
                bounds.size.x * 0.9f,
                extraHeight
            );

            Gizmos.DrawWireCube(boxCenter, boxSize);
        }
#endif
    }
}
