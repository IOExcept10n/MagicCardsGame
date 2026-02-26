using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using TMPro;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Cards.Presentation
{
    public class DiscardView : MonoBehaviour
    {
        [SerializeField] RectTransform dropZone;
        [SerializeField] TMP_Text indicator;

        public RectTransform DropZone => dropZone;

        public void UpdateCount(int count) => indicator.text = count.ToString();
    }
}
