using System.Collections.Generic;
using System.Linq;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Events;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills
{
    /// <summary>
    /// Component responsible for managing a character's skills.
    /// <br/>
    /// Handles skill storage, execution, cooldowns, pausing, and active skill processes.
    /// </summary>
    public class SkillComponent : CharacterComponent, ISkillStorage, ISkillController, ISkillRuntime
    {
        private readonly Dictionary<SkillDefinition, SkillSlot> _slots = new();
        private readonly List<ISkillProcess> _activeProcesses = new();
        private bool _paused = false;

        /// <inheritdoc/>
        public SkillDefinition GetSkillById(string skillId) => _slots.Keys.FirstOrDefault(x => x.Id == skillId);

        /// <summary>
        /// Adds a skill to the component and creates a corresponding skill slot.
        /// </summary>
        /// <param name="definition">The skill definition to add.</param>
        public void AddSkill(SkillDefinition definition) => _slots[definition] = new SkillSlot(definition);

        /// <summary>
        /// Removes a skill from the component.
        /// </summary>
        /// <param name="definition">The skill definition to remove.</param>
        /// <returns>True if the skill was removed; otherwise, false.</returns>
        public bool RemoveSkill(SkillDefinition definition) => _slots.Remove(definition);

        /// <summary>
        /// Checks if the specified skill can currently be used in the given context.
        /// </summary>
        /// <param name="definition">The skill definition to check.</param>
        /// <param name="context">Execution context for the skill.</param>
        /// <returns>True if the skill can be used; otherwise, false.</returns>
        public bool CanUseSkill(SkillDefinition definition, SkillContext context)
            => Character.ControlLock.IsSkillAllowed && _slots.TryGetValue(definition, out var slot) && slot.CanUse(context);

        /// <summary>
        /// Uses the specified skill and returns the running skill process.
        /// <br/>
        /// Starts tracking the process and broadcasts a <see cref="SkillStartedEvent"/>.
        /// </summary>
        /// <param name="definition">The skill to execute.</param>
        /// <param name="context">Execution context for the skill.</param>
        /// <returns>The active <see cref="ISkillProcess"/> if executed; otherwise, null.</returns>
        public ISkillProcess UseSkill(SkillDefinition definition, SkillContext context)
        {
            if (!Character.ControlLock.IsSkillAllowed || !_slots.TryGetValue(definition, out var slot) || !slot.CanUse(context))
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

        /// <summary>
        /// Pauses all skill updates, including cooldowns and active processes.
        /// </summary>
        public void Pause() => _paused = true;

        /// <summary>
        /// Resumes skill updates after being paused.
        /// </summary>
        public void Resume() => _paused = false;

        /// <summary>
        /// Interrupts all currently active skill processes immediately.
        /// </summary>
        public void InterruptAll() => _activeProcesses.ForEach(p => p.Interrupt());

        /// <summary>
        /// Updates skill slots and active skill processes each frame.
        /// <br/>
        /// Handles ticking cooldowns, progressing skill processes, and cleaning up finished skills.
        /// </summary>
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
