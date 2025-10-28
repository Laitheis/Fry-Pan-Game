using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PancakeSpawnerController : MonoBehaviour
{
    [SerializeField] PrefabSpawner2D _prefabSpawner;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Spawn()
    {
        if (GameManager.instance.allPancakes.Count != 0)
            Destroy(GameManager.instance.allPancakes[0].gameObject);
        EventSystem.current.SetSelectedGameObject(null);
        _prefabSpawner.Spawn();
    }
}
