using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public class TickTimer
    {
        private float _timeElapsed;
        private bool _paused;

        public TickTimer(float interval)
        {
            Interval = interval;
        }

        public TickTimer(float interval, bool autoReset)
        {
            Interval = interval;
            AutoReset = autoReset;
        }

        public float Interval { get; set; }

        public bool AutoReset { get; set; } = true;

        public event Action OnElapsed = delegate { };

        public bool Tick(float deltaTime)
        {
            if (_paused)
                return false;

            _timeElapsed += deltaTime;
            if (_timeElapsed > Interval)
            {
                _timeElapsed -= Interval;
                OnElapsed();
                if (!AutoReset) _paused = true;
                return true;
            }
            return false;
        }

        public void Reset()
        {
            _timeElapsed = 0;
            _paused = false;
        }

        public void Stop()
        {
            _timeElapsed = 0;
            _paused = true;
        }

        public void Pause() => _paused = true;

        public void Play() => _paused = false;
    }
}
