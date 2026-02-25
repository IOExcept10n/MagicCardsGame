using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Core
{
    public interface ITargetable
    {
        Transform Transform { get; }
        bool IsAlive { get; }
    }
}
