using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace GenericScripts
{
    public class OnTrigger : MonoBehaviour
    {
        [SerializeField] private UnityEvent onTrigger;

        private void OnTriggerEnter2D(Collider2D col)
        {
            onTrigger.Invoke();
        }
    }
}
