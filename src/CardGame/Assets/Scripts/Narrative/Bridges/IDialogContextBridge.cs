using System;
using System.Collections.Generic;
using System.Text;
using MIDIFrogs.DialogSystem.Core;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative.Bridges
{
    public interface IDialogContextBridge
    {
        void Inject(IDialogContext dialogContext, NarrativeContext narrativeContext);
        void Extract(IDialogContext dialogContext, NarrativeContext narrativeContext);
    }
}
