using MIDIFrogs.CardGame.Assets.Scripts.Cards.Runtime;
using MIDIFrogs.CardGame.Assets.Scripts.Input;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation.Targeting
{
    public class DirectionalTargeting : TargetingMode
    {
        private LineRenderer line;
        private Transform player;
        private CardInputAdapter input;

        private const float minLength = 0.1f;
        private const float visualLength = 3f;

        public override void Enter()
        {
            player = panel.Character.transform;
            input = panel.Input;

            var go = new GameObject("DirectionalLine");
            line = go.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.material = panel.Targeting.LineMaterial;
            line.endColor = Color.black;
            line.startColor = Color.white;
        }

        public override void Update()
        {
            Vector3 direction = ResolveDirection();

            if (direction.sqrMagnitude < minLength * minLength)
            {
                line.enabled = false;
                return;
            }

            direction.Normalize();

            Vector3 start = player.position;
            Vector3 end = start + direction * visualLength;

            line.enabled = true;
            line.SetPosition(0, start);
            line.SetPosition(1, end);

            if (input.CastPressed)
            {
                panel.PlaySelected(new CardInputData(null, start + direction));
            }
        }

        public override void Exit()
        {
            if (line != null)
                Object.Destroy(line.gameObject);
        }

        public override void TryReleaseCast()
        {
            if (castOnRelease)
            {
                Vector3 direction = ResolveDirection();

                if (direction.sqrMagnitude < minLength * minLength)
                {
                    return;
                }

                panel.PlaySelected(new CardInputData(null, player.position + direction));
            }
        }

        private Vector3 ResolveDirection()
        {
            // If gamepad — take stick value
            if (input.IsGamepadAim)
                return input.Aim;

            // If mouse — Aim will be screen position
            Vector3 world = Camera.main.ScreenToWorldPoint(input.Aim);
            world.z = player.position.z;
            return world - player.position;
        }
    }

}
