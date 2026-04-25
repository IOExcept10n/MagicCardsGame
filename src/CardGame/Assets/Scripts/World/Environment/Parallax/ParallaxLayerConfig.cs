using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Parallax
{
    [CreateAssetMenu(menuName = "World/Parallax Layer Config")]
    public class ParallaxLayerConfig : ScriptableObject
    {
        [Header("Follow")]
        [Range(-1f, 2f)]
        public float followFactor = 0.5f;

        [Header("Auto Movement")]
        public Vector2 autoVelocity;

        [Header("Axis Control")]
        public bool affectX = true;
        public bool affectY = false;

        [Header("Looping")]
        public bool looping = false;
        public float loopWidth = 20f;
    }
}
