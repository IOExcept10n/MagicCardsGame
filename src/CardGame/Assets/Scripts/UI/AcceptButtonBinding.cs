using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI
{
    internal class AcceptButtonBinding : MonoBehaviour
    {
        [SerializeField] private Button button;

        private void Update()
        {
            if (!button.interactable || !button.isActiveAndEnabled)
                return;

            if (Gamepad.current?.buttonSouth.wasPressedThisFrame == true ||
                Keyboard.current.enterKey.wasPressedThisFrame)
            {
                 button.onClick.Invoke();
            }
        }
    }
}
