using System.Collections.Generic;
using UnityEngine;


public class PancakeController : MonoBehaviour
{
    public List<PancakePartController> parts;


    public void SetFryState(float value)
    {
        foreach (var part in parts)
        {
            part.SetFryState(value);
        }
    }
}
