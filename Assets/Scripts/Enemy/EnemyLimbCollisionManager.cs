using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cade.Enemy
{
    public class EnemyLimbCollisionManager : MonoBehaviour
    {
        private EnemyDeath body;

        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            
        }

        public void SetBody(EnemyDeath handler)
        {
            body = handler;
        }

        void OnCollisionEnter2D(Collision2D col)
        {
            if (body)
            {
                body.OnLimbCollision(col, this.gameObject);
            }
        }
    }
}
