using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GridParticleSpawner))]
public class FryParticlesController : MonoBehaviour
{
    GridParticleSpawner _spawner;
    [SerializeField] Collider2DContacts _panContacts;
    [SerializeField] Grid _grid;
    void Start()
    {
        _spawner = GetComponent<GridParticleSpawner>();
    }

    // Update is called once per frame
    void Update()
    {
        List<Vector2> contacts = _panContacts.CurrentContactPoints;

        if (contacts.Count == 0)
        {
            return;
        }


        List<Vector2Int> fryLine = new();

        Vector3Int prevPos = _grid.WorldToCell(new Vector3(contacts[0].x, contacts[0].y, 0));
        for (int i = 1; i < contacts.Count; i++)
        {
            Vector3Int currentPos = _grid.WorldToCell(new Vector3(contacts[i].x, contacts[i].y, 0));
            fryLine.AddRange(Bresenham.GetLine(new Vector2Int(prevPos.x, prevPos.y), new Vector2Int(currentPos.x, currentPos.y)));
        }


        _spawner.spawnCells = fryLine;
        _spawner.SpawnParticles();
    }
}
