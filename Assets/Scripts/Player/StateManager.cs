using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class StateManager : MonoBehaviour
    {
        private bool _locked;
        private bool _awaitingLock;
        private bool _swingConnected;
        private bool _awaitingSwingConnection;
        private bool _grabConnected;
        private bool _awaitingGrabConnection;

        private bool _swinging;
        private bool _grabbing;

        public bool Locked { get { return _locked; } set { _locked = value; } }
        public bool AwaitingLock { get { return _awaitingLock; } set { _awaitingLock = value; } }
        public bool SwingConnected { get { return _swingConnected; } set { _swingConnected = value; } }
        public bool AwaitingSwingConnection { get { return _awaitingSwingConnection; } set { _awaitingSwingConnection = value; } }
        public bool GrabConnected { get { return _grabConnected; } set { _grabConnected = value; } }
        public bool AwaitingGrabConnection { get { return _awaitingGrabConnection; } set { _awaitingGrabConnection = value; } }
        public bool Swinging { get { return _swinging; } set { _swinging = value; } }
        public bool Grabbing {  get { return _grabbing; } set { _grabbing = value; } }
    }
}
