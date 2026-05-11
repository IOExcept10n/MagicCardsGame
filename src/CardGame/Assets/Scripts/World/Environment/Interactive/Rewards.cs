using System;
using System.Collections.Generic;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Interactive
{
    public static class Rewards
    {
        public static Action<Vector3, IEnumerable<Sprite>> Presenter;

        public static void Show(Vector3 worldOrigin, IEnumerable<Sprite> icons)
        {
            Presenter?.Invoke(worldOrigin, icons);
        }
    }
}
