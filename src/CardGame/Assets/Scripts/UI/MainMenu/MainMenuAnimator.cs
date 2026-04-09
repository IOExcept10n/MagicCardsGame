using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.MainMenu
{
    public class MainMenuAnimator : MonoBehaviour
    {
        [Header("Fade")]
        [SerializeField] private CanvasGroup fadeOverlay;
        [SerializeField] private float fadeDuration = 0.5f;

        [Header("Menu")]
        [SerializeField] private RectTransform[] menuButtons;
        [SerializeField] private float slideDuration = 0.4f;
        [SerializeField] private float slideOffsetX = -300f;
        [SerializeField] private float delayBetweenButtons = 0.1f;

        [Header("Parallel Slide Configuration")]
        [SerializeField] private int parallelSlideCount = 1;

        private Vector2[] _targetPositions;

        private void Awake()
        {
            CachePositions();
            PrepareInitialState();
        }

        private void CachePositions()
        {
            _targetPositions = new Vector2[menuButtons.Length];

            for (int i = 0; i < menuButtons.Length; i++)
            {
                _targetPositions[i] = menuButtons[i].anchoredPosition;
            }
        }

        private void PrepareInitialState()
        {
            for (int i = 0; i < menuButtons.Length; i++)
            {
                var pos = _targetPositions[i];
                pos.x += slideOffsetX;
                menuButtons[i].anchoredPosition = pos;
            }

            fadeOverlay.alpha = 0f;
            fadeOverlay.blocksRaycasts = false;
        }

        public async UniTask PlayIntro()
        {
            await SlideInButtons();
        }

        public async UniTask FadeOut()
        {
            await Fade(1f);
        }

        private async UniTask SlideInButtons()
        {
            float totalDuration = slideDuration + delayBetweenButtons * (menuButtons.Length - 1);
            float parallelOffset = slideDuration / parallelSlideCount;

            var allTasks = new List<UniTask>();

            for (int i = 0; i < menuButtons.Length; i++)
            {
                int taskIndex = i;
                allTasks.Add(UniTask.Defer(async () =>
                {
                    float delay = taskIndex * parallelOffset;
                    await UniTask.Delay((int)((delay + (taskIndex / parallelSlideCount) * delayBetweenButtons) * 1000));

                    await Slide(menuButtons[taskIndex], _targetPositions[taskIndex]);
                }));
            }

            await UniTask.WhenAll(allTasks);
        }

        private async UniTask Slide(RectTransform rect, Vector2 target)
        {
            Vector2 start = rect.anchoredPosition;
            float time = 0f;

            while (time < slideDuration)
            {
                time += Time.deltaTime;
                float t = time / slideDuration;

                rect.anchoredPosition = Vector2.Lerp(start, target, t);
                await UniTask.Yield();
            }

            rect.anchoredPosition = target;
        }

        private async UniTask Fade(float target)
        {
            fadeOverlay.blocksRaycasts = true;

            float start = fadeOverlay.alpha;
            float time = 0f;

            while (time < fadeDuration)
            {
                time += Time.deltaTime;
                float t = time / fadeDuration;

                fadeOverlay.alpha = Mathf.Lerp(start, target, t);
                await UniTask.Yield();
            }

            fadeOverlay.alpha = target;
        }
    }
}
