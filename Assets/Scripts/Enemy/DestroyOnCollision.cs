using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cade.Enemy
{
    public class DestroyOnCollision : MonoBehaviour
    {
        void OnCollisionEnter(Collision col)
        {
            Destroy(gameObject);
        }
    }
}
