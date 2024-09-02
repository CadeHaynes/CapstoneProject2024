using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyScoreDisplay : MonoBehaviour
{
    private Transform position;
    private Camera cam;
    private Text text;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = cam.WorldToScreenPoint(position.position);
    }

    public void ActivateDisplay(Transform pos, Camera camera, float score)
    {
        position = pos;
        cam = camera;
        text = gameObject.GetComponent<Text>();
        text.text = score.ToString();
    }
}
