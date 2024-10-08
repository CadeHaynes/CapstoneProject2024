using UnityEngine;
using Enemy;
using System.Runtime.CompilerServices;

namespace Health
{
    public class DeadRagdollHealth : CharacterHealth
    {
        private bool _dead = true;

        public override void Start()
        {
            base.Start();

        }

        protected override void _die()
        {
            return;
        }

        protected override void _damageExtraEffects(Damage damage)
        {
            _applyBloodEffects(new Damage(damage.Severity * 10.0f, damage.Type));

            for (int i = 0; i < (int)(damage.Severity / 2.0f); i++)
            {
                _injure();
            }
        }
    }
}
