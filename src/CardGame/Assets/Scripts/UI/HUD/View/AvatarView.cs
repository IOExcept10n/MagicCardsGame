using MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.Models;
using UnityEngine;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.HUD.View
{
    internal class AvatarView : MonoBehaviour
    {
        [SerializeField] private Image avatar;

        public void Bind(CharacterState state)
        {
            //avatar.sprite = state.Owner.AvatarSprite; // TODO
        }
    }
}
