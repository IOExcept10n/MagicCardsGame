using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models;
using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.View;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Animators
{
    internal class EffectsAnimator
    {
        private readonly Transform container;
        private readonly EffectIconView prefab;
        private readonly EffectsModel model;

        private readonly Dictionary<string, EffectIconView> active = new();

        public EffectsAnimator(Transform container, EffectIconView prefab, EffectsModel model)
        {
            this.container = container;
            this.prefab = prefab;
            this.model = model;
        }

        public void Bind()
        {
            model.OnChanged += Sync;
            Sync();
        }

        private void Sync()
        {
            var current = model.Effects;

            foreach (var key in active.Keys.ToList())
            {
                if (!current.Any(e => e.Definition.Id == key))
                {
                    Object.Destroy(active[key].gameObject);
                    active.Remove(key);
                }
            }
            
            foreach (var effect in current)
            {
                if (!active.TryGetValue(effect.Definition.Id, out var view))
                {
                    view = Object.Instantiate(prefab, container);
                    view.Bind(effect);

                    view.transform.localScale = Vector3.zero;
                    view.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);

                    active.Add(effect.Definition.Id, view);
                }
                else
                {
                    view.UpdateStacks(effect.Level);
                }
            }
        }
    }
}
