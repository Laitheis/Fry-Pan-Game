using UnityEngine;
using UnityEngine.Events;

public class PrefabSpawner2D : MonoBehaviour
{
    public UnityEvent<GameObject> onSpawn;

    [SerializeField] Transform _instantiatePosition;
    [SerializeField] Transform _parent;
    [SerializeField] GameObject _prefab;
    [SerializeField] Vector2 _launchDirection = Vector2.right;
    [SerializeField] float _launchForce = 10f;
    [SerializeField] string _rigidbodyChildName;
    public void Spawn()
    {
        if (_prefab != null && _instantiatePosition != null)
        {
            Rigidbody2D rb = null;
            GameObject instance = Instantiate(_prefab, _instantiatePosition.position, _instantiatePosition.rotation, _parent);
            if (_rigidbodyChildName == string.Empty )
            {
                rb = GetComponent<Rigidbody2D>();
            }
            else
            {
                Transform rbChild = instance.transform.Find(_rigidbodyChildName);
                rb = rbChild?.GetComponent<Rigidbody2D>();
            }

            if (rb != null)
            {
                rb.AddForce(_launchDirection.normalized * _launchForce, ForceMode2D.Impulse);
            }

            onSpawn?.Invoke(instance);
        }
    }
}
