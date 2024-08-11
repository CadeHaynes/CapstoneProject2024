using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class StateManager : MonoBehaviour
    {
        [SerializeField] private bool _debugging;
        private bool _locked;
        private bool _awaitingLock;
        private bool _connected;
        private bool _awaitingConnection;

        private bool _swinging;
        private bool _grabbing;

        private void Update()
        {
            if (_debugging)
            {
                Debug.Log("Locked State: " + _locked);
                Debug.Log("Awaiting Locked State: " + _awaitingLock);
                Debug.Log("Connected State: " + _connected);
                Debug.Log("Awaiting Connection State: " + _awaitingConnection);
                Debug.Log("Swinging State: " + _swinging);
                Debug.Log("Grabbing State: " + _grabbing);
            }
        }

        public bool Locked { get { return _locked; } set { _locked = value; } }
        public bool AwaitingLock { get { return _awaitingLock; } set { _awaitingLock = value; } }
        public bool Connected { get { return _connected; } set { _connected = value; } }
        public bool AwaitingConnection { get { return _awaitingConnection; } set { _awaitingConnection = value; } }
        public bool Swinging { get { return _swinging; } set { _swinging = value; } }
        public bool Grabbing {  get { return _grabbing; } set { _grabbing = value; } }
    }
}
