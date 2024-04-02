using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

namespace Cade.Testing
{
    public class ExampleHazardRandomizer : MonoBehaviour
    {
        int randResult;
        GameObject childObj; //stores the active child data

        [SerializeField] int objCount; //this would be used for creating more of the hazards - to cover a wider area without making more prefabs/etc.

        void Awake()
        {
            //random
            var limit = transform.childCount;

            randResult = Random.Range(0, limit); //sets 'randResult' to random value between 0 and 'limit'.

            childObj = transform.GetChild(randResult).gameObject; //sets 'childObj' to the randomly selected child game object

            childObj.SetActive(true); //sets the child game object to active.

            //object count
            if (objCount > 1)
            {
                objCount = 1; //ensures 'objCount' isn't less than one
            }

            var renderer = childObj.GetComponent<MeshRenderer>(); //used later for getting child objects' bounds

            var objOffset = new UnityEngine.Vector3(renderer.bounds.size.x, 0, 0); //sets offset equal to child's width

            for (int i = 0; i < objCount; i++) //the loop creates each clone of the child object until there are as many as 'objCount'
            {
                var offset = objOffset * (i + 1);
                Instantiate(childObj, childObj.transform.position + objOffset, UnityEngine.Quaternion.identity, transform);
            }
        }

        void Update()
        {
            // :)
        }
    }
}