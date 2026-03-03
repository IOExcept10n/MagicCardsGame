using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Players
{
    /// <summary>
    /// Base class to play feedback actions of a specific type.
    /// </summary>
    /// <typeparam name="TAction">Type of feedback action.</typeparam>
    public abstract class FeedbackPlayer<TAction> : MonoBehaviour, IFeedbackPlayer<TAction>
        where TAction : FeedbackAction
    {
        private readonly List<RunningAction> _running = new();

        private int _currentMaxPriority = int.MinValue;

        /// <summary>
        /// Play a feedback action.
        /// </summary>
        /// <param name="action">Action to play.</param>
        public void Play(TAction action)
        {
            if (action == null) return;

            // Check if the action should interrupt lower-priority actions
            if (action.Interrupt)
            {
                if (_running.Count > 0 && _currentMaxPriority > action.Priority)
                    return;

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

        /// <summary>
        /// Stop all running actions.
        /// </summary>
        public void Stop() => StopAllInternal();

        /// <summary>
        /// Updates currently running actions by decrementing time left.
        /// Should be called every frame or via <see cref="Update"/>.
        /// </summary>
        /// <param name="deltaTime">Time passed since last tick.</param>
        public void Tick(float deltaTime)
        {
            if (_running.Count == 0) return;

            for (int i = _running.Count - 1; i >= 0; i--)
            {
                var r = _running[i];
                r.TimeLeft -= deltaTime;

                if (r.TimeLeft <= 0f)
                    _running.RemoveAt(i);
            }

            RecalculateMaxPriority();

            if (_running.Count == 0)
                OnAllFinished();
        }

        /// <summary>
        /// Called when all feedback actions have finished.
        /// </summary>
        protected virtual void OnAllFinished() { }

        /// <summary>
        /// Implementation of how to start playing an action.
        /// </summary>
        /// <param name="action">Action to play.</param>
        protected abstract void OnPlay(TAction action);

        /// <summary>
        /// Implementation called when all actions are stopped.
        /// </summary>
        protected abstract void OnStopAll();

        /// <summary>
        /// Default Unity update loop to tick actions.
        /// </summary>
        protected virtual void Update() => Tick(Time.deltaTime);

        /// <summary>
        /// Recalculates the maximum priority among running actions.
        /// </summary>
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

        /// <summary>
        /// Stops all running actions internally and resets priority tracking.
        /// </summary>
        private void StopAllInternal()
        {
            if (_running.Count == 0) return;

            _running.Clear();
            _currentMaxPriority = int.MinValue;
            OnStopAll();
        }

        /// <summary>
        /// Internal class for tracking currently running actions.
        /// </summary>
        private class RunningAction
        {
            public TAction Action;
            public int Priority;
            public float TimeLeft;
        }
    }
}
