using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cade.Testing
{
    public class DestroyOnCollision : MonoBehaviour
    {
        void OnCollisionEnter(Collision col)
        {
            Destroy(gameObject);
        }
    }
}
