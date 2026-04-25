using UnityEngine;
using System.Collections.Generic;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Parallax
{
    public class ParallaxSystem : MonoBehaviour
    {
        public Transform cameraTransform;
        public List<ParallaxLayer> layers;

        private Vector3 _lastCameraPosition;
        private bool _initialized = false;

        public void Initialize()
        {
            _lastCameraPosition = cameraTransform.position;

            foreach (var layer in layers)
                layer.Init(_lastCameraPosition);

            _initialized = true;
        }

        private void LateUpdate()
        {
            if (!_initialized) return;
            Vector3 currentCameraPos = cameraTransform.position;
            Vector3 delta = currentCameraPos - _lastCameraPosition;

            foreach (var layer in layers)
                layer.UpdateLayer(delta, Time.deltaTime);

            _lastCameraPosition = currentCameraPos;
        }
    }
}
