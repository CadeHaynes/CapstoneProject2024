using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundMovement : MonoBehaviour
{
    [SerializeField] private Transform start;
    [SerializeField] private Transform end;

    [SerializeField] private float speed;
    
    private void Update()
    {
        float step = speed * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x, end.position.y), step);

        if (transform.position.y == end.position.y)
        {
            transform.position = new Vector2(transform.position.x, start.position.y);
        }
    }
}
