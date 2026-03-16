using System;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI
{
    [Serializable]
    public class AIVisionParams
    {
        [SerializeField] private float visionRadius = 10;
        [SerializeField] private float targetMemoryTime = 2f;
        [SerializeField] private float visionAngle = 45;
        [SerializeField] private TargetLayers visibleLayers;

        public float VisionRadius { get => visionRadius; set => visionRadius = value; }
        public float TargetMemoryTime { get => targetMemoryTime; set => targetMemoryTime = value; }
        public float VisionAngle { get => visionAngle; set => visionAngle = value; }
        public TargetLayers VisibleLayers { get => visibleLayers; set => visibleLayers = value; }
    }
}
