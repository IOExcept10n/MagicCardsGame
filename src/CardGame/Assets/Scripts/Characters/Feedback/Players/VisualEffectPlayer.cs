using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Players
{
    public class VisualEffectPlayer : FeedbackPlayer<VisualEffectFeedbackAction>
    {
        private readonly List<GameObject> instantiatedObjects = new();

        protected override void OnPlay(VisualEffectFeedbackAction action)
        {
            GameObject instance = action.AttachToSource ? Instantiate(action.ParticleSystemPrefab, transform) : Instantiate(action.ParticleSystemPrefab, transform.position, Quaternion.identity);
            instantiatedObjects.Add(instance);
        }

        protected override void OnStopAll()
        {
            for (int i = 0; i < instantiatedObjects.Count; i++)
            {
                if (instantiatedObjects[i] != null)
                    Destroy(instantiatedObjects[i]);
            }
            instantiatedObjects.Clear();
        }

        protected override void OnAllFinished() => instantiatedObjects.RemoveAll(x => x == null);
    }
}