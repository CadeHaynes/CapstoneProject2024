using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FadeIn : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private float fadeSpeed;

    private void Start()
    {
        image.color = new Color(image.color.r, image.color.g, image.color.b, 1);
    }

    private void Update()
    {
        image.color = new Color(image.color.r, image.color.g, image.color.b, image.color.a - (Time.deltaTime * fadeSpeed));

        if (image.color.a == 0)
        {
            Destroy(gameObject);
        }
    }
}
