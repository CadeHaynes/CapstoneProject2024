using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cade.Enemy
{
    [Serializable]
    public class GunPosPair
    {
        public GameObject gun;
        public Vector3 position;
        public List<float> rotations;
    }

    [Serializable]
    public enum GunChoice
    {
        Pistol,
        Assault,
        Heavy,
        Shotgun
    }

    public class EnemyGunAssign : MonoBehaviour
    {
        public EnemyGunAssignList gunList;

        //this version of EquipGun is old, and MAY be irrelevant now, but would need to check over enemy prefabs.
        /*public void EquipGun(GameObject gun, Transform hand)
        {
            if (gun && hand && gunList.FindGunInList(gun.name))
            {
                var gunClone = Instantiate(gun, hand);
                gunClone.gameObject.GetComponent<Rigidbody2D>().simulated = false;
                gunClone.transform.localPosition = gunList.FindPosInList(gun.name);
            }
        }*/

        public GameObject EquipGun(GunChoice gun, Transform hand)
        {
            GameObject gunObj = gunList.GunObject(gun);

            if (gunObj && hand && gunList.FindGunInList(gunObj.name))
            {
                //print("this is being called");
                GameObject gunClone = Instantiate(gunObj, hand);
                gunClone.GetComponent<Rigidbody2D>().simulated = false;
                gunClone.transform.localPosition = gunList.FindPosInList(gunObj.name);
                return gunClone;
            }

            return null;
        }

        public GameObject GunObject(GunChoice gun)
        {
            return gunList.GunObject(gun);
        }
    }
}