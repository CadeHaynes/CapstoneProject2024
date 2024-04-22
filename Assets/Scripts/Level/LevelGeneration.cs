using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Cade.Level
{
    public class LevelGeneration : MonoBehaviour
    {
        [Header("Level Storage")]
        [SerializeField] GameObject _levelStart; //stores the starting room layout
        [SerializeField] List<GameObject> _levelsEasy; //stores all easy room layouts
        [SerializeField] List<GameObject> _levelsMedium; //stores all medium room layouts
        [SerializeField] List<GameObject> _levelsHard; //stores all hard room layouts
        [SerializeField] GameObject _levelEnd; //stores the ending room layout

        [Header("Level Generation Settings")]
        [Range(0,99)]
        [SerializeField] int _easyCount; //how many easy levels are generated
        [Range(0,99)]
        [SerializeField] int _mediumCount; //how many medium levels are generated
        [Range(0,99)]
        [SerializeField] int _hardCount; //how many hard levels are generated

        Vector3 lastPos;

        void Start()
        {
            //Sets the amount of levels generated to be no higher than the amount of stored levels
            if (_easyCount > _levelsEasy.Count)
            {
                _easyCount = _levelsEasy.Count;
            }

            if (_mediumCount > _levelsMedium.Count)
            {
                _mediumCount = _levelsMedium.Count;
            }

            if (_hardCount > _levelsHard.Count)
            {
                _hardCount = _levelsHard.Count;
            }

            //Sets lastPos to where the object currently is (to set where the first layout will be generated)
            SetLastPos(_levelStart);

            //Call GenerateDifficulty for each difficulty as well as the end level
            GenerateDifficulty(_levelsEasy, _easyCount);
            GenerateDifficulty(_levelsMedium, _mediumCount);
            GenerateDifficulty(_levelsHard, _hardCount);
            GenerateLayout(_levelEnd);
        }

        void Update()
        {
            
        }
        
        //Calls GenerateLayout equal to the parsed int (which is the relevant easy/medium/hard count)
        void GenerateDifficulty(List<GameObject> list, int count)
        {
            for (int i = 0; i < count; i++)
            {
                GenerateLayout(list);
            }
        }

        //Instantiates a level layout from the parsed list (which would be levels_easy/medium/hard) before removing it
        void GenerateLayout(List<GameObject> list)
        {
            var randResult = Random.Range(0, list.Count);
            
            GameObject layout = Instantiate(list[randResult], lastPos, transform.rotation);

            list.Remove(list[randResult]);
            
            SetLastPos(layout);
        }

        //Instantiates the parsed layout
        void GenerateLayout(GameObject obj)
        {
            GameObject layout = Instantiate(obj, lastPos, transform.rotation);

            SetLastPos(layout);
        }

        //Sets lastPos based on the parsed layout (has child gameObject with next pos for generation)
        void SetLastPos(GameObject layout)
        {
            //For loop to find the layout's child gameobject that stores where the exit of the room is (accounts for inconsistent entry/exit positions when generating)
            for (int i = 0; i < layout.transform.childCount; i++)
            {
                if (layout.transform.GetChild(i).tag == "Room Layout") //should be changed later
                {
                    lastPos = layout.transform.GetChild(i).position;
                    break;
                }
            }
        }
    }
}
