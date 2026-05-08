using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Control.AI.States;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Characters.Beedom.States
{
    internal class BeedomSpawning : StoredState
    {
        private readonly SkillDefinition spawnSkill;

        public BeedomSpawning(AIContext context) : base(context)
        {
            spawnSkill = context.GetParameters<BeedomAIParams>().SpawnSkill;
        }

        public override AIDecision Decide(float deltaTime)
        {
            var context = new SkillContext()
            {
                Source = Context.Character,
                Direction = new(Context.CharacterContext.Rng.Range(-1f, 1f), Context.CharacterContext.Rng.Range(-1f, 1f))
            };

            if (Context.Character.Skills.CanUseSkill(spawnSkill, context))
                return AIDecision.UseSkill(spawnSkill, context);

            return AIDecision.Idle;
        }
    }
}
