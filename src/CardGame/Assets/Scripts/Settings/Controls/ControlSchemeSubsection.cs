using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace MIDIFrogs.CardGame.Assets.Scripts.Settings.Controls
{
    public class ControlSchemeSubsection
    {
        public string SchemeName { get; }
        public IReadOnlyList<InputBindingEntry> Entries { get; }

        public ControlSchemeSubsection(InputActionAsset asset, string schemeName, bool excludeMouseBindings)
        {
            SchemeName = schemeName;
            var list = new List<InputBindingEntry>();

            foreach (var map in asset.actionMaps)
            {
                if (map.name != "Player" && map.name != "CardUI") continue;

                foreach (var action in map.actions)
                {
                    for (int i = 0; i < action.bindings.Count; i++)
                    {
                        var b = action.bindings[i];
                        if (b.isComposite) continue;
                        if (string.IsNullOrEmpty(b.groups) || !b.groups.Contains(schemeName)) continue;
                        if (excludeMouseBindings && IsMouseBinding(b)) continue;

                        list.Add(new InputBindingEntry(map, action, i));
                    }
                }
            }

            Entries = list;
        }

        private static bool IsMouseBinding(InputBinding binding)
        {
            string path = binding.effectivePath;
            return !string.IsNullOrEmpty(path) && path.StartsWith("<Mouse>");
        }
    }
}
