using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Players
{
    public abstract class FeedbackPlayer<TAction> : MonoBehaviour, IFeedbackPlayer<TAction> where TAction : FeedbackAction
    {
        private readonly List<RunningAction> _running = new();

        private int _currentMaxPriority = int.MinValue;

        public void Play(TAction action)
        {
            if (action == null)
                return;

            if (action.Interrupt)
            {
                if (_running.Count > 0 && _currentMaxPriority > action.Priority)
                {
                    return;
                }

                StopAllInternal();
            }

            OnPlay(action);

            _running.Add(new RunningAction
            {
                Action = action,
                TimeLeft = action.Duration,
                Priority = action.Priority
            });

            if (action.Priority > _currentMaxPriority)
                _currentMaxPriority = action.Priority;
        }

        public void Stop() => StopAllInternal();

        public void Tick(float deltaTime)
        {
            if (_running.Count == 0)
                return;

            for (int i = _running.Count - 1; i >= 0; i--)
            {
                var r = _running[i];
                r.TimeLeft -= deltaTime;

                if (r.TimeLeft <= 0f)
                {
                    _running.RemoveAt(i);
                }
            }

            RecalculateMaxPriority();

            if (_running.Count == 0)
            {
                OnAllFinished();
            }
        }

        protected virtual void OnAllFinished()
        {
        }

        protected abstract void OnPlay(TAction action);

        protected abstract void OnStopAll();

        protected virtual void Update() => Tick(Time.deltaTime);

        private void RecalculateMaxPriority()
        {
            int max = int.MinValue;

            for (int i = 0; i < _running.Count; i++)
            {
                if (_running[i].Priority > max)
                    max = _running[i].Priority;
            }

            _currentMaxPriority = max;
        }

        private void StopAllInternal()
        {
            if (_running.Count == 0)
                return;

            _running.Clear();
            _currentMaxPriority = int.MinValue;

            OnStopAll();
        }

        private class RunningAction
        {
            public TAction Action;
            public int Priority;
            public float TimeLeft;
        }
    }
}