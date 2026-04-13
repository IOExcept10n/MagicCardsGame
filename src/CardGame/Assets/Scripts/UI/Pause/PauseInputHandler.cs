using MIDIFrogs.CardGame.Assets.Scripts.Input;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Pause
{
    public class PauseInputHandler : MonoBehaviour
    {
        [SerializeField] private PlayerInteractionInputAdapter input;
        [SerializeField] private PauseController controller;

        public void CheckInputs()
        {
            if (input.PausePressed)
            {
                controller.TogglePause();
            }
        }
    }
}
