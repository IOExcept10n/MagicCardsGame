using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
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
                _targetPositions[i] = menuButtons[i].anchoredPosition;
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
            var tweens = new List<UniTask>();

            float parallelOffset = slideDuration / parallelSlideCount;

            for (int i = 0; i < menuButtons.Length; i++)
            {
                int index = i;

                float delay =
                    index * parallelOffset +
                    (index / parallelSlideCount) * delayBetweenButtons;

                var tween = menuButtons[index]
                    .DOAnchorPos(_targetPositions[index], slideDuration)
                    .SetEase(Ease.OutCubic)
                    .SetDelay(delay)
                    .SetLink(gameObject);

                tweens.Add(tween.AsyncWaitForCompletion().AsUniTask());
            }

            await UniTask.WhenAll(tweens);
        }

        private async UniTask Fade(float target)
        {
            fadeOverlay.blocksRaycasts = true;

            await fadeOverlay
                .DOFade(target, fadeDuration)
                .SetEase(Ease.Linear)
                .SetLink(gameObject)
                .AsyncWaitForCompletion()
                .AsUniTask();
        }
    }
}
