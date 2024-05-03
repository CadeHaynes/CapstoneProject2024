using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cade.Enemy
{
    public class DestroyOnCollision : MonoBehaviour
    {
        void OnCollisionEnter2D(Collision2D col)
        {
            Destroy(gameObject);
        }
    }
}
