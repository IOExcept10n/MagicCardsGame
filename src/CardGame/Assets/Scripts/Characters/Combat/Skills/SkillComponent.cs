using System.Collections.Generic;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Events;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    public class SkillComponent : CharacterComponent, ISkillStorage, ISkillController, ISkillRuntime
    {
        private readonly Dictionary<SkillDefinition, SkillSlot> _slots = new();
        private readonly List<ISkillProcess> _activeProcesses = new();

        private bool _paused = false;

        public bool IsBlocked { get; }

        public void AddSkill(SkillDefinition definition) => _slots[definition] = new SkillSlot(definition);

        public bool RemoveSkill(SkillDefinition definition) => _slots.Remove(definition);

        public bool CanUseSkill(SkillDefinition definition, SkillContext context) => !IsBlocked && _slots.TryGetValue(definition, out var slot) && slot.CanUse(context);

        public ISkillProcess UseSkill(SkillDefinition definition, SkillContext context)
        {
            if (IsBlocked || !_slots.TryGetValue(definition, out var slot) || !slot.CanUse(context))
                return null;

            var process = slot.Use(context);
            if (process != null)
            {
                _activeProcesses.Add(process);
                BroadcastEvent(new SkillStartedEvent(gameObject, definition));
                return process;
            }

            return null;
        }

        public void Pause() => _paused = true;

        public void Resume() => _paused = false;

        public void InterruptAll() => _activeProcesses.ForEach(p => p.Interrupt());

        private void Update()
        {
            if (_paused) return;

            foreach (var slot in _slots.Values)
                slot.Tick(Time.deltaTime);

            for (int i = _activeProcesses.Count - 1; i >= 0; i--)
            {
                var p = _activeProcesses[i];
                p.Tick(Time.deltaTime);

                if (p.IsFinished)
                    _activeProcesses.RemoveAt(i);
            }
        }
    }
}