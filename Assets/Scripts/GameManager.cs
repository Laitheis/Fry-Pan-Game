using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public List<Transform> allPancakes;
    [SerializeField] Transform _pcContainer;
    private void Awake()
    {
        instance = this;
    }
    void Update()
    {
        for (int i = 0; i < _pcContainer.childCount; i++)
        {
            Transform child = _pcContainer.GetChild(i);
            if (allPancakes.Contains(child) == false)
            {
                allPancakes.Add(child);
            }

        }
        List<Transform> temp = new(allPancakes);

        foreach (var item in temp)
        {
            if (item == null)
            {
                allPancakes.Remove(item);
            }
        }
    }
}
