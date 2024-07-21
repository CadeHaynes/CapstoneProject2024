using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

namespace Cade.Enemy
{
    [CreateAssetMenu(menuName = "Enemy/Gun Assign List",fileName = "GunAssignList")]
    public class EnemyGunAssignList : ScriptableObject
    {
        public List<GunPosPair> gunAndPos;

        public GameObject GunObject(GunChoice gun)
        {
            switch (gun)
            {
                case GunChoice.Pistol:
                    return FindGunInList("Pistol");
                case GunChoice.Assault:
                    return FindGunInList("Assault");
                case GunChoice.Heavy:
                    return FindGunInList("Heavy");
                case GunChoice.Shotgun:
                    return FindGunInList("Shotgun");
                default:
                    return null;
            }
        }

        public GameObject FindGunInList(string str)
        {
            for (int i = 0; i < gunAndPos.Count; i++)
            {
                if (gunAndPos[i].gun.name == str)
                {
                    return gunAndPos[i].gun;
                }
            }

            return null;
        }

        public Vector3 FindPosInList(string str)
        {
            for (int i = 0; i < gunAndPos.Count; i++)
            {
                if (gunAndPos[i].gun.name == str)
                {
                    return gunAndPos[i].position;
                }
            }

            return Vector3.zero;
        }

        public List<float> FindRotationsInList(string str)
        {
            for (int i = 0; i < gunAndPos.Count; i++)
            {
                if (gunAndPos[i].gun.name == str)
                {
                    return gunAndPos[i].rotations;
                }
            }

            return null;
        }
    }
}
