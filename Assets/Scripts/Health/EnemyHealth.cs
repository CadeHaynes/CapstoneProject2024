using UnityEngine;
using Enemy;

namespace Health
{
    public class EnemyHealth : CharacterHealth
    {
        [SerializeField] private BaseRagdollBalance _balancer;
        [SerializeField] private EnemyScore _enemyScore;
        [SerializeField] private int _killScore;

        private bool _dead = false;

        public override void Start()
        {
            base.Start();
            
            _balancer = gameObject.GetComponentInParent<BaseRagdollBalance>();
        }

        protected override void _die()
        {
            if (!_dead)
            {
                _balancer.alive = false;
                _enemyScore.AddScore(_killScore);
                _dead = true;
            }
        }

        protected override void _damageExtraEffects(Damage damage)
        {
            _applyBloodEffects(new Damage(damage.Severity * 10.0f, damage.Type));

            for (int i = 0; i < (int)(damage.Severity / 2.0f); i++)
                _injure();
        }
    }
}
