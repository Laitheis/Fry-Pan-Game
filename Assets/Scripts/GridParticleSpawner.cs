using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridParticleSpawner : MonoBehaviour
{
    public ParticleSystem particlePrefab;
    public List<Vector2Int> spawnCells = new List<Vector2Int>();
    [Range(0f, 1f)]
    public float spawnProbability = 1f;

    [SerializeField] Grid _grid;
    [SerializeField] Transform _parent;

    Dictionary<Vector2Int, ParticleSystem> _currentParticlesDict = new();

    [ContextMenu(nameof(SpawnParticles))]
    public void SpawnParticles()
    {
        foreach (Vector2Int cell in spawnCells)
        {
            if (Random.value <= spawnProbability)
            {
                if (_currentParticlesDict.ContainsKey(cell))
                {
                    continue;
                }
                
                Vector3 spawnPos = _grid.GetCellCenterWorld(new Vector3Int(cell.x, cell.y, 0));

                ParticleSystem psInstance = Instantiate(particlePrefab, spawnPos, Quaternion.identity, _parent);
                float destroyDelay = psInstance.main.duration;

                (Vector2Int, ParticleSystem) ps = (cell, psInstance);

                _currentParticlesDict.Add(ps.Item1, ps.Item2);

                //чтобы все партиклы успели раствориться
                destroyDelay *= 2;
                StartCoroutine(DestroyAfterDelay(ps, destroyDelay));
            }
        }
    }
    public void ClearAll()
    {
        StopAllCoroutines();
        List<Vector2Int> keys = new(_currentParticlesDict.Keys);
        foreach (var item in keys)
        {
            Destroy(_currentParticlesDict[item].gameObject);
            _currentParticlesDict.Remove(item);
        }
    }
    IEnumerator DestroyAfterDelay((Vector2Int, ParticleSystem) ps, float delay)
    {
        yield return new WaitForSeconds(delay);

        _currentParticlesDict.Remove(ps.Item1);
        Destroy(ps.Item2.gameObject);
    }
}
