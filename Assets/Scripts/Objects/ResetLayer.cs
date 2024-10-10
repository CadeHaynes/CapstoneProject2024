using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetLayer : MonoBehaviour
{
    [SerializeField] private int _layer = 12;

    private IEnumerator SetLayer(float time)
    {
        yield return new WaitForSeconds(time);

        gameObject.layer = _layer;
    }

    public void ResetDefaultLayer()
    {
        StartCoroutine(SetLayer(0.5f));
    }
}
