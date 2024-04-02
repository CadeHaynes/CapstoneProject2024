using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using UnityEngine;

namespace Cade.Testing
{
    public class ExampleLayoutManager : MonoBehaviour
    {
        int randResult;
        int roomLimit;
        GameObject currentLayout;

        void Start()
        {
            roomLimit = transform.childCount;

            for (int i = 0; i < roomLimit; i++)
            {
                var room = transform.GetChild(i).gameObject;

                GenerateLayout(room);
            }
        }

        void GenerateLayout(GameObject room)
        {
            var layouts = new List<GameObject>();

            for (int i = 0; i < room.transform.childCount; i++)
            {
                if (room.transform.GetChild(i).tag == "Room Layout")
                {
                    layouts.Add(room.transform.GetChild(i).gameObject);
                }
            }

            randResult = Random.Range(0, layouts.Count);

            currentLayout = layouts[randResult]; //sets 'childObj' to the randomly selected child game object

            currentLayout.SetActive(true); //if the layout isn't active, sets it to active
        }
    }
}