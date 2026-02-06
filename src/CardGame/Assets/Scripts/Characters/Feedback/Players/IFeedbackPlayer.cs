using System;
using MIDIFrogs.CardGame.Characters.Feedback.Actions;

namespace MIDIFrogs.CardGame.Characters.Feedback.Players
{
    public interface IFeedbackPlayer<TAction> where TAction : FeedbackAction
    {
        void Play(TAction action);
        void Stop();
    }
}
