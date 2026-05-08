using System;
using System.Collections.Generic;
using System.Text;
using MIDIFrogs.CardGame.Assets.Scripts.Narrative.ContextAccessors;

namespace MIDIFrogs.CardGame.Assets.Scripts.Narrative
{
    public static class DialogContextRouter
    {
        public static ItemContextAccessor Items { get; } = new();

        public static CardContextAccessor Cards { get; } = new();
    }
}
