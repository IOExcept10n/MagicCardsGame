using System;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Control
{
    public class CharacterControlLock
    {
        private ControlRestrictions _restrictions;

        public bool IsMovementAllowed =>
            !_restrictions.HasFlag(ControlRestrictions.Movement);

        public bool IsSkillAllowed =>
            !_restrictions.HasFlag(ControlRestrictions.Skills);

        public void Add(ControlRestrictions flags)
        {
            _restrictions |= flags;
        }

        public void Remove(ControlRestrictions flags)
        {
            _restrictions &= ~flags;
        }

        public void LockAll()
        {
            _restrictions = ControlRestrictions.All;
        }

        public void Clear()
        {
            _restrictions = ControlRestrictions.None;
        }
    }

    [Flags]
    public enum ControlRestrictions
    {
        None = 0,
        Movement = 1 << 0,
        Skills = 1 << 1,
        All = ~0
    }
}
