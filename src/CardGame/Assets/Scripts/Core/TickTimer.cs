using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public class TickTimer
    {
        private float _timeElapsed;
        private bool _paused;

        public float ElapsedTime => _timeElapsed;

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
                if (!AutoReset) _paused = true;
                OnElapsed();
                _timeElapsed -= Interval;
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