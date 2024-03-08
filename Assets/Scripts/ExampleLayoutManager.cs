using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExampleLayoutManager : MonoBehaviour
{
    int randResult;
    int limit;
    Transform currentLayoutEnd;
    GameObject currentLayout;

    [SerializeField] Transform player; //This will be used to track player's position to update levels based on where they are

    void Start()
    {
        limit = transform.childCount;
        
        GenerateLayout(transform.position);

        GenerateLayout(currentLayoutEnd.position);
    }

    void Update()
    {
        if (player.position.x >= currentLayout.transform.position.x)
        {
            GenerateLayout(currentLayoutEnd.position);
        }
    }

    void GenerateLayout(Vector3 pos)
    {
        randResult = Random.Range(0, limit); //sets 'randResult' to random value between 0 and 'limit'.

        currentLayout = transform.GetChild(randResult).gameObject; //sets 'childObj' to the randomly selected child game object

        if (!currentLayout.activeSelf)
        {
            currentLayout.transform.position = pos;
            currentLayout.SetActive(true); //if the layout isn't active, sets it to active
        }
        else
        {
            var clonedLayout = Instantiate(currentLayout, pos, Quaternion.identity);
            clonedLayout.SetActive(true);
            currentLayout = clonedLayout;
        }

        currentLayoutEnd = currentLayout.transform.GetChild(0).transform;
    }
}
