using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnityExtensions : MonoBehaviour
{
    /*
     * This method can be called to check if a layer is inside of a layermask
     */
    public static bool IsInLayerMask(LayerMask mask, int layer)
    {
        return ((mask.value & (1 << layer)) != 0);
    }
}
