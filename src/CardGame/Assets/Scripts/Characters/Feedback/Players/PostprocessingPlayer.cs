using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Players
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