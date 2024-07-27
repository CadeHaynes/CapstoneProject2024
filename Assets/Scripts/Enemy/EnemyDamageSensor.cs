using System.Collections;
using System.Collections.Generic;
using Cade.Enemy;
using UnityEngine;

namespace Cade.Enemy
{
    public class EnemyDamageSensor : MonoBehaviour
    {
        [SerializeField] private float immuneTimer;

        private Dictionary<Collider2D, float> damageMemory = new Dictionary<Collider2D, float>();
        private List<Collider2D> memoryIndex = new List<Collider2D>();
        private float hazardDamage = 0;

        public float HazardDamage
        {
            get
            {
                return hazardDamage;
            }
        }

        // Start is called before the first frame update
        void Start()
        {
            
        }

        /*
        *   Update increments the immuneTimer of each of the collider memories in the dictionary.
        *   Once a collider's timer hits or goes below 0, it is removed from both dictionary and list.
        */
        void Update()
        {
            if (memoryIndex.Count != 0)
            {
                for (int i = 0; i < memoryIndex.Count; i++)
                {
                    damageMemory[memoryIndex[i]] -= Time.deltaTime;
                    if (damageMemory[memoryIndex[i]] >= 0)
                    {
                        damageMemory.Remove(memoryIndex[i]);
                        memoryIndex.Remove(memoryIndex[i]);
                    }
                }
            }
        }

        /*
        *   Adds the collider to the dictionary (with the immunityTime as the value) and list that help
        *   control enemy being hit only once from a collider.
        */
        public void SetColliderMemory(Collider2D col)
        {
            damageMemory.Add(col, immuneTimer);
            memoryIndex.Add(col);
        }

        public bool CheckColliderInMemory(Collider2D col)
        {
            if (damageMemory.ContainsKey(col))
            {
                return true;
            }

            return false;
        }

        public void AddHazards(float damage)
        {
            hazardDamage += damage;
        }
    }
}