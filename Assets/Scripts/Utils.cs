using NUnit;
using System;
using System.Net;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Utils
{
    public static bool LineOfSight(GameObject origin, GameObject target)
    {
        return LineOfSight(origin, target.transform.position);
    }

    public static bool LineOfSight(GameObject origin, Vector3 target)
    {
        int barrier = 1 << LayerMask.NameToLayer("Barrier");
        var blocked = Physics.Linecast(origin.transform.position, target, barrier);
        return !blocked;
    }

    public static Vector3 GroundPoint(GameObject obj)
    {
        Renderer rend = obj.GetComponent<Renderer>();
        Vector3 center = rend.bounds.center;

        return new Vector3(center.x, rend.bounds.min.y, center.z);
    }

    public static bool AlmostEqual(float a, float b, float tolerance = 0.00001f)
    {
        float diff = Math.Abs(a - b);
        if (diff <= tolerance)
            return true;

        return diff <= Math.Max(Math.Abs(a), Math.Abs(b)) * tolerance;
    }

    public static bool CompareColor32(Color32 c1, Color32 c2)
    {
        return c1.r == c2.r &&
               c1.g == c2.g &&
               c1.b == c2.b &&
               c1.a == c2.a;
    }
}


