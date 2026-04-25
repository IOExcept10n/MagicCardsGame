using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Parallax
{
    public class ParallaxLayer : MonoBehaviour
    {
        public ParallaxLayerConfig config;

        private Vector3 _initialPosition;
        private Vector3 _currentOffset;

        public void Init(Vector3 initialPosition)
        {
            UpdatePosition(initialPosition);
            _initialPosition = initialPosition;
            _currentOffset = Vector3.zero;
        }

        public void UpdateLayer(Vector3 cameraDelta, float deltaTime)
        {
            if (config == null) return;

            Vector3 followMove = cameraDelta * config.followFactor;

            if (!config.affectX) followMove.x = 0;
            if (!config.affectY) followMove.y = 0;

            _initialPosition += followMove;

            Vector3 autoMove = (Vector3)(config.autoVelocity * deltaTime);
            _currentOffset += autoMove;

            Vector3 finalPos = _initialPosition + _currentOffset;

            if (config.looping)
                finalPos = ApplyLoop(finalPos);

            UpdatePosition(finalPos);
        }

        private Vector3 ApplyLoop(Vector3 position)
        {
            float width = config.loopWidth;

            float baseX = _initialPosition.x;
            float offsetX = position.x - baseX;

            offsetX = Mathf.Repeat(offsetX, width);

            position.x = baseX + offsetX;

            return position;
        }

        private void UpdatePosition(Vector3 position)
        {
            transform.position = new Vector3(position.x, position.y, transform.position.z);
        }
    }
}
