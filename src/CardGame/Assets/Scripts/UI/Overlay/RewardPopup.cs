using System.Collections;
using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Overlay
{
    public class RewardPopup : MonoBehaviour
    {
        [SerializeField] private Image iconTemplate;
        [SerializeField] private float riseDistance = 80f;
        [SerializeField] private float duration = 1.2f;
        [SerializeField] private float spreadX = 24f;
        [SerializeField] private float perIconDelay = 0.08f;
        [SerializeField] private Vector2 worldOffset = new(0f, 1f);

        private static GameObject prefab;

        public static void RegisterPrefab(GameObject popupPrefab)
        {
            prefab = popupPrefab;
            Rewards.Presenter = Show;
        }

        public static void Show(Vector3 worldOrigin, IEnumerable<Sprite> icons)
        {
            if (prefab == null) return;
            if (icons == null) return;

            var instance = Instantiate(prefab);
            var popup = instance.GetComponent<RewardPopup>();
            if (popup == null)
            {
                Destroy(instance);
                return;
            }

            popup.Begin(worldOrigin, icons);
        }

        private void Begin(Vector3 worldOrigin, IEnumerable<Sprite> icons)
        {
            iconTemplate.gameObject.SetActive(false);

            var spriteList = new List<Sprite>();
            foreach (var s in icons) if (s != null) spriteList.Add(s);

            if (spriteList.Count == 0)
            {
                Destroy(gameObject);
                return;
            }

            StartCoroutine(Run(worldOrigin, spriteList));
        }

        private IEnumerator Run(Vector3 worldOrigin, List<Sprite> sprites)
        {
            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                var existing = FindFirstObjectByType<Canvas>();
                if (existing != null)
                {
                    transform.SetParent(existing.transform, false);
                    canvas = existing;
                }
            }

            var cam = Camera.main;

            var coroutines = new List<Coroutine>();
            for (int i = 0; i < sprites.Count; i++)
            {
                var icon = Instantiate(iconTemplate, iconTemplate.transform.parent);
                icon.gameObject.SetActive(true);
                icon.sprite = sprites[i];

                float xOffset = (i - (sprites.Count - 1) * 0.5f) * spreadX;
                coroutines.Add(StartCoroutine(AnimateIcon(icon, worldOrigin, cam, xOffset, i * perIconDelay)));
            }

            float total = duration + (sprites.Count - 1) * perIconDelay;
            yield return new WaitForSeconds(total + 0.05f);
            Destroy(gameObject);
        }

        private IEnumerator AnimateIcon(Image icon, Vector3 worldOrigin, Camera cam, float xOffset, float delay)
        {
            if (delay > 0f) yield return new WaitForSeconds(delay);

            float t = 0f;
            var rt = icon.rectTransform;

            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / duration);

                Vector3 anchored = WorldToAnchored(worldOrigin + (Vector3)worldOffset, cam, rt.parent as RectTransform);
                anchored.x += xOffset;
                anchored.y += riseDistance * p;
                rt.anchoredPosition = anchored;

                var color = icon.color;
                color.a = 1f - p;
                icon.color = color;

                yield return null;
            }

            Destroy(icon.gameObject);
        }

        private static Vector2 WorldToAnchored(Vector3 worldPos, Camera cam, RectTransform parent)
        {
            if (cam == null || parent == null) return Vector2.zero;
            Vector2 screen = cam.WorldToScreenPoint(worldPos);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screen, null, out var local);
            return local;
        }
    }
}
