using DG.Tweening;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.View
{
    public class EffectIconView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text stacks;

        public void Bind(IReadOnlyEffectInstance effect)
        {
            icon.sprite = effect.Definition.Icon;
            stacks.text = effect.Level > 1 ? effect.Level.ToString() : "";
        }

        public void UpdateStacks(int stacks)
        {
            this.stacks.text = stacks > 1 ? stacks.ToString() : "";

            transform
                .DOScale(1.2f, 0.1f)
                .SetLoops(2, LoopType.Yoyo);
        }
    }
}
