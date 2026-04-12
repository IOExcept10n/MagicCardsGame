using System;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Damage;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable]
    public class ProjectileAttack : InstantSkillBase<ProjectileAttack>
    {
        public float speed;
        public float damage;
        public GameObject projectilePrefab;
        public LayerMask enemyLayer;
        public float projectileMass = 1f;

        protected override void Perform(SkillContext context)
        {
            Debug.Log($"{context.Source} is attacking towards {context.Direction}");

            Vector2 origin = context.Source.transform.position;
            Vector2 direction = context.Direction?.normalized ?? Vector2.right;


            GameObject projectile = GameObject.Instantiate(projectilePrefab, origin, Quaternion.identity);

            if (projectile.TryGetComponent<Projectile>(out var projComponent))
            {
                projComponent.InitializeAndLaunch(direction, speed, damage, enemyLayer, context.Source.gameObject, projectileMass);
            }
            else
            {
                Debug.LogError("Projectile prefab does not have a Projectile component!");
            }

        }
    }
}
