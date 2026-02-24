using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Players
{
    public interface IFeedbackPlayer<TAction> where TAction : FeedbackAction
    {
        void Play(TAction action);
        void Stop();
    }
}
