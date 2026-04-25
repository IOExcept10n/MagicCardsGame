using UnityEngine;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.UI.Overlay
{
    public enum InputActionType
    {
        Interact,
        Pause,
        Inventory
    }

    public class InputBindingResolver : MonoBehaviour
    {
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private InputActionAsset inputAsset;

        private InputActionMap map;

        private void Awake()
        {
            map = inputAsset.FindActionMap("Player");
        }

        public string GetBindingDisplay(InputActionType actionType)
        {
            string actionName = actionType switch
            {
                InputActionType.Interact => "Interact",
                InputActionType.Pause => "Pause",
                InputActionType.Inventory => "Inventory",
                _ => null
            };

            if (actionName == null)
                return "?";

            var action = map.FindAction(actionName);

            if (action == null)
                return "?";

            int bindingIndex = GetBindingIndex(action);

            if (bindingIndex < 0)
                return "?";

            return action.GetBindingDisplayString(bindingIndex);
        }

        private int GetBindingIndex(InputAction action)
        {
            var scheme = playerInput.currentControlScheme;

            for (int i = 0; i < action.bindings.Count; i++)
            {
                var binding = action.bindings[i];

                if (!string.IsNullOrEmpty(binding.groups) &&
                    binding.groups.Contains(scheme))
                {
                    return i;
                }
            }

            return 0; // fallback
        }
    }
}
