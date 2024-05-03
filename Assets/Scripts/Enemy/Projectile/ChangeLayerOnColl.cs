using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ChangeLayerOnColl : MonoBehaviour
{
    [SerializeField] int _layerChangeTo;
    [SerializeField] LayerMask _layerCheckingFor;

    void OnCollisionEnter2D(Collision2D col)
        {            
            if ((_layerCheckingFor.value & 1 << col.gameObject.layer) != 0 && gameObject.layer != _layerChangeTo)
            {
                gameObject.layer = _layerChangeTo;
            }
        }
}
