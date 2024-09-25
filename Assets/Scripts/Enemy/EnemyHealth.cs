using UnityEngine;
using Enemy;

namespace Health
{
    public class EnemyHealth : CharacterHealth
    {
        [SerializeField] BaseRagdollBalance _balancer;

        public override void Start()
        {
            base.Start();
            
            _balancer = gameObject.GetComponentInParent<BaseRagdollBalance>();
        }

        protected override void _die()
        {
            _balancer.alive = false;
        }

        protected override void _damageExtraEffects(Damage damage)
        {
            _applyBloodEffects(new Damage(damage.Severity * 10.0f, damage.Type));

            for (int i = 0; i < (int)(damage.Severity / 2.0f); i++)
                _injure();
        }
    }
}
