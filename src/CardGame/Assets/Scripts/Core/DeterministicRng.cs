using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public class DeterministicRng : Random
    {
        public float Range(float minInclusive, float maxExclusive)
        {
            if (minInclusive >= maxExclusive)
                throw new ArgumentOutOfRangeException("minInclusive should be less than maxExclusive.");
            float sample = (float)Sample();
            return minInclusive + sample * (maxExclusive - minInclusive);
        }
    }
}
