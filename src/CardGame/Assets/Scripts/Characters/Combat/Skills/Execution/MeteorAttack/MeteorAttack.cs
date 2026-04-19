using Codice.CM.Common;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Movement.Capabilities;
using System;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Skills.Execution
{
    [Serializable] 
    public class MeteorAttack : InstantSkillBase<MeteorAttack>
    {
        //может быть нужно будет добавить рейндж для спавна, чтобы метеор не падал слишком далеко от помеченной точки, но пока что пусть будет по всей камере
        public GameObject meteorPrefab;
        public float extraHeight = 1f;
        public float damage;
        public LayerMask enemyLayer;
        public float speed = 10f;
        public float projectileMass = 3f;

        private Camera MainCamera => Camera.main;

        protected override bool CanExecute(SkillContext context) => context.WorldPoint is Vector2 point;
        protected override void Perform(SkillContext context)
        {
            Vector2 origin = GetTopSpawnPosition();

            if (context.WorldPoint is Vector2 targetPoint)
            {
                Vector2 direction = targetPoint - origin;
                Vector2 normalizedDirection = direction.normalized;

                GameObject meteor = GameObject.Instantiate(meteorPrefab, origin, Quaternion.identity);

                if (meteor.TryGetComponent<Projectile>(out var projComponent))
                {
                    projComponent.InitializeAndLaunch(normalizedDirection, speed, damage, enemyLayer, context.Source, projectileMass);
                }
                else
                {
                    Debug.LogError("Projectile prefab does not have a Projectile component!");
                }
            }
        }

        private Vector2 GetTopSpawnPosition()
        {
            float halfHeight = MainCamera.orthographicSize;
            float halfWidth = halfHeight * MainCamera.aspect;

            Vector2 camPos = MainCamera.transform.position;

            float randomX = UnityEngine.Random.Range(
                camPos.x - halfWidth,
                camPos.x + halfWidth
            );

            float y = camPos.y + halfHeight + extraHeight;

            return new Vector2(randomX, y);
        }
    }
}
