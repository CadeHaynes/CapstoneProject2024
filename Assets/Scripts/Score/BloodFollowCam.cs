using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;

namespace Score
{
    public class BloodFollowCam : MonoBehaviour
    {
        private Camera cameraObj;
        private Vector3 position = new Vector3(0,0,0);

        public void SetFollow(Camera cam, Vector3 pos)
        {
            cameraObj = cam;
            position = pos;
        }

        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            if (cameraObj && position != new Vector3(0,0,0))
            {
                transform.position = cameraObj.ScreenToWorldPoint(position);
            }
        }
    }
}