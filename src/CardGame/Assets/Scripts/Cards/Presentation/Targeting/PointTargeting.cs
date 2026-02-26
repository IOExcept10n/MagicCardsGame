using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Input;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation.Targeting
{
    
    public class PointTargeting : TargetingMode
    {
        private GameObject cursor;
        private Transform player;
        private CardInputController input;
        private Camera cam;

        private Vector3 currentWorldPos;

        private const float gamepadSpeed = 20f;
        private const float maxDistance = 10f;

        public override void Enter()
        {
            player = panel.Character.transform;
            input = panel.Input;
            cam = Camera.main;

            cursor = Object.Instantiate(panel.Targeting.WorldCursorPrefab);
            cursor.name = "PointCursor";

            currentWorldPos = player.position;
            cursor.transform.position = currentWorldPos;
        }

        public override void Update()
        {
            UpdateCursorPosition();

            if (input.CastPressed)
            {
                panel.PlaySelected(new CardInputData(null, currentWorldPos));
            }
        }

        public override void Exit()
        {
            if (cursor != null)
                Object.Destroy(cursor);
        }

        public override void TryReleaseCast()
        {
            if (castOnRelease)
                panel.PlaySelected(new CardInputData(null, currentWorldPos));
        }

        private void UpdateCursorPosition()
        {
            if (input.IsGamepadAim)
            {
                Vector2 stick = input.Aim;

                Vector3 delta = gamepadSpeed * Time.deltaTime * stick;

                currentWorldPos += delta;

                // Limit the radius
                Vector3 offset = currentWorldPos - player.position;
                if (offset.magnitude > maxDistance)
                {
                    offset = offset.normalized * maxDistance;
                    currentWorldPos = player.position + offset;
                }
            }
            else
            {
                Vector2 screenPos = input.Aim;

                Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, cam.nearClipPlane));

                world.z = player.position.z;
                currentWorldPos = world;
            }

            cursor.transform.position = currentWorldPos;
        }
    }

}
