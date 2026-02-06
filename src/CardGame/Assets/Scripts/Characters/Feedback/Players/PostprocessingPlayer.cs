using System;
using MIDIFrogs.CardGame.Characters.Feedback.Actions;

namespace MIDIFrogs.CardGame.Characters.Feedback.Players
{
    public class PostprocessingPlayer : FeedbackPlayer<PostprocessingFeedbackAction>
    {
        protected override void OnPlay(PostprocessingFeedbackAction action)
        {
            throw new NotImplementedException();
        }

        protected override void OnStopAll()
        {
            throw new NotImplementedException();
        }
    }
}