using MIDIFrogs.CardGame.Assets.Scripts.Characters;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Combat.Mana;
using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Drops
{
    public class Spirit : MonoBehaviour
    {
        [SerializeField] private float homingSpeed = 6f;
        [SerializeField] private float bobAmplitude = 0.1f;
        [SerializeField] private float bobFrequency = 2f;
        [Min(1)][SerializeField] private int manaAmount = 1;

        private Vector3 idleOrigin;
        private Transform homingTarget;
        private bool collected;

        public bool Collected => collected;

        public void SetHomingTarget(Transform target)
        {
            if (collected) return;
            homingTarget = target;
        }

        private void Awake()
        {
            idleOrigin = transform.position;
        }

        private void Update()
        {
            if (collected) return;
            if (homingTarget != null)
            {
                transform.position = Vector3.MoveTowards(transform.position, homingTarget.position, homingSpeed * Time.deltaTime);
            }
            else
            {
                float y = idleOrigin.y + Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
                transform.position = new Vector3(idleOrigin.x, y, idleOrigin.z);
            }
        }

        public void Collect(Character player)
        {
            if (collected || player == null) return;
            collected = true;

            var mana = player.Get<ManaSystem>();
            if (mana != null) mana.Restore(manaAmount);

            Destroy(gameObject);
        }
    }
}
