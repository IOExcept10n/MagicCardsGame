using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    class LightningEffect : MonoBehaviour
    {
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private float lifetime = 1f;
        public void Draw(Vector2 start, Vector2 end)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, start);
            lineRenderer.SetPosition(1, end);

            DestroyAfterDelay().Forget();
        }

        private async UniTaskVoid DestroyAfterDelay()
        {
            await UniTask.Delay(TimeSpan.FromSeconds(lifetime));
            Destroy(gameObject);
        }
    }
}