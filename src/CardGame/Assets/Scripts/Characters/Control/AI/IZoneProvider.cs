using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI
{
    public interface IZoneProvider
    {
        Vector2 GetCenter();
        float GetRadius();
        Vector2 GetSize();
        bool IsInside(Vector2 position);
    }
}
