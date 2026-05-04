using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI
{
    public class AIContext
    {
        public AIContext(
            Character character,
            CharacterContext characterContext,
            AIPerception perception,
            AIVisionParams visionParams,
            AIParams aiParams,
            AIZones zones)
        {
            Character = character;
            CharacterContext = characterContext;
            Vision = new();
            Perception = perception;
            VisionParams = visionParams;
            Parameters = aiParams;
            Zones = zones;
        }

        public AIZones Zones { get; }
        
        public Character Character { get; }

        public CharacterContext CharacterContext { get; }

        public VisionAIContext Vision { get; }

        public AIVisionParams VisionParams { get; }

        public AIParams Parameters { get; }

        public AIPerception Perception { get; }

        public TParameters GetParameters<TParameters>() where TParameters : AIParams => (TParameters)Parameters;

        public class VisionAIContext
        {
            public List<ITargetable> VisibleTargets { get; } = new();

            public ITargetable PriorityTarget => VisibleTargets.FirstOrDefault();

            public Vector2 LookDirection { get; set; }
        }
    }
}
