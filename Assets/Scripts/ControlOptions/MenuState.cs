using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuState : MonoBehaviour
{
    public static bool ToggleGrab = true;
    public static bool InvertForces;
    public static bool InvertLaunch;
    public static bool ParallelRetraction;
    public static bool RotatingForces;

    public void UpdateToggleGrab(bool val)
    {
        ToggleGrab = val;
        Debug.Log(ToggleGrab);
    }

    public void UpdateInvertForces(bool val)
    {
        InvertForces = val;
    }

    public void UpdateInvertLaunch(bool val)
    {
        InvertLaunch = val;
    }

    public void UpdateParallelRetraction(bool val)
    {
        ParallelRetraction = val;
    }

    public void UpdateRotatingForces(bool val)
    {
        RotatingForces = val;
    }
}
