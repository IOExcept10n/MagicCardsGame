using System;
using System.Collections.Generic;
using System.Text;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Storage.Models
{
    [System.Serializable]
    public class ObjectState
    {
        public bool isActive;
        public bool isOpened;
        public bool isReleased;
        public int customState;
    }
}
