using System;
using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Configuration
{
    [CreateAssetMenu(menuName = "AI/AI Configuration")]
    public class AIConfiguration : ScriptableObject
    {
        [SerializeField] private List<SerializableType<StoredState>> states = new();
        [SerializeField] private AIVisionParams visionParams = new();
        [SerializeField] private AIParams aiParams;
        [SerializeReference] private AIPerception perception = new();

        private void OnEnable()
        {
            if (aiParams == null)
                aiParams = new();
        }

        public IReadOnlyList<Type> StateTypes => states.Select(x => x.type).ToList();

        public AIPerception Perception => perception;

        public AIVisionParams VisionParams => visionParams;

        public AIParams Params => aiParams;
    }
}
