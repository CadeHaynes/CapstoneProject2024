using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    
    public class PlayerState : MonoBehaviour
    {
        /*
         * This class stores information about the player's state
         */

        /*
         * _swinging is true when the player is attached to a wall and swinging
         * _grabbing is true when the player is grabbing an object
         * _locked is true when the player is locked in place
         */
        private bool _swinging;
        private bool _grabbing;
        private bool _locked;

        /*
         * Each correspond to the state for the tentacle assigned to each action
         */
        private TentacleState _swingTentacleState;
        private TentacleState _grabTentacleState;
        private TentacleState _lockTentacleState;

        public bool Swinging { get { return _swinging; } set { _swinging = value; } }
        public bool Grabbing { get { return _grabbing; } set { _grabbing = value; } }
        public bool Locked { get { return _locked; } set { _locked = value; } }
        public TentacleState SwingTentacleState { get { return _swingTentacleState; }  set { _swingTentacleState = value; } }
        public TentacleState GrabTentacleState { get { return _grabTentacleState; } set { _grabTentacleState = value; } }
        public TentacleState LockTentacleState { get { return _lockTentacleState; } set { _lockTentacleState = value; } }
    }

    public enum TentacleState
    {
        /*
         * Free refers to not in use or active
         * Awaiting is the period it takes for the tentacle to reach their connection point
         * Connected is when the tentacle has reached the connection point
         */
        Free,
        Awaiting,
        Connected
    }
}
