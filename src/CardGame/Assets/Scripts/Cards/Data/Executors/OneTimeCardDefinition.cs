using MIDIFrogs.CardGame.Assets.Scripts.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Data.Executors
{
    [CreateAssetMenu(menuName = "Cards/Executors/One-time Card Definition")]
    class OneTimeCardDefinition : CardExecutionDefinition
    {
        public override void Execute(CardExecutionContext ctx)
        {
            ctx.DiscardPile.Pop();
        }
    }
}
