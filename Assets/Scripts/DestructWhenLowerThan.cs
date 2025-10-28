using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestructWhenLowerThan : MonoBehaviour
{
    public float value;
    public Transform tracked;

    // Update is called once per frame
    void Update()
    {
        if (tracked.position.y < value)
        {
            Destroy(gameObject);
        }        
    }
}
