using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using MIDIFrogs.CardGame.Assets.Scripts.Core;
using MIDIFrogs.CardGame.Assets.Scripts.Narrative.Bridges;
using MIDIFrogs.DialogSystem.Core;
using MIDIFrogs.DialogSystem.UI;
using MIDIFrogs.DialogSystem.Unity.Conversion;
using MIDIFrogs.DialogSystem.Unity.Data;
using MIDIFrogs.DialogSystem.Unity.Integration;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative
{
    public class DialogueAdapter : MonoBehaviour
    {
        private readonly Dictionary<DialogAsset, Dialog> cache = new();
        [SerializeField] private DialogRootView rootView;

        private DialogService dialogService;

        private readonly List<IDialogContextBridge> contextBridges = new()
        {
            new InventoryContextBridge(),
        };

        private void Awake()
        {
            dialogService = new DialogService(rootView);
        }

        public async UniTask<NarrativeResult> Play(DialogAsset asset, NarrativeContext context)
        {
            if (!ModalStateService.TryEnter(ModalState.Dialogue))
                return default;

            try
            {
                var dialogContext = new DialogContext();

                foreach (var bridge in contextBridges)
                    bridge.Inject(dialogContext, context);

                dialogService.SetContext(dialogContext);
                if (!cache.TryGetValue(asset, out var imported))
                    imported = cache[asset] = DialogImporter.Import(asset);
                await dialogService.Play(imported);

                foreach (var bridge in contextBridges)
                    bridge.Extract(dialogContext, context);

                NarrativeResult result = new()
                {
                    IsSuccessful = true
                };

                return result;
            }
            finally
            {
                ModalStateService.Exit(ModalState.Dialogue);
            }
        }
    }
}
