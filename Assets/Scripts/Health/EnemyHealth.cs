using UnityEngine;
using Enemy;

namespace Health
{
    public class EnemyHealth : CharacterHealth
    {
        [SerializeField] private BaseRagdollBalance _balancer;
        [SerializeField] private EnemyScore _enemyScore;
        [SerializeField] private int _baseKillScore;
        [SerializeField] private int _injuryScoreIncrement;
        private int _totalKillScore;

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
                _totalKillScore += _baseKillScore;
                _enemyScore.AddScore(_totalKillScore);
                _dead = true;
            }
        }

        protected override void _damageExtraEffects(Damage damage)
        {
            _totalKillScore = 0;

            _applyBloodEffects(new Damage(damage.Severity * 10.0f, damage.Type));

            for (int i = 0; i < (int)(damage.Severity / 2.0f); i++)
            {
                _injure();
                _totalKillScore += _injuryScoreIncrement;
            }
        }
    }
}
