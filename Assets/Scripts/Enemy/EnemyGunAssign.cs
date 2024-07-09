using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Timeline.Actions;
using UnityEngine;

namespace Cade.Enemy
{
    [Serializable]
    public class GunPosPair
    {
        public GameObject gun;
        public Vector3 position;
    }

    public class EnemyGunAssign : MonoBehaviour
    {
        public List<GunPosPair> gunAndPos;
        Dictionary<GameObject, Vector3> guns = new Dictionary<GameObject, Vector3>();

        void Start()
        {
            foreach (GunPosPair pair in gunAndPos)
            {
                guns[pair.gun] = pair.position;
            }
        }

        void Update()
        {
            
        }

        public void EquipGun(GameObject gun, Transform hand)
        {
            if (gun && hand && guns.ContainsKey(gun))
            {
                var gunClone = Instantiate(gun, hand);
                gunClone.gameObject.GetComponent<Rigidbody2D>().simulated = false;
                gunClone.transform.localPosition = guns[gun];
            }
        }
    }
}