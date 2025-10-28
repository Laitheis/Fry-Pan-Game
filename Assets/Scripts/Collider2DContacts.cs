using System.Collections.Generic;
using UnityEngine;

public class Collider2DContacts : MonoBehaviour
{
    List<Vector2> _currentContactPoints = new();
    public List<Vector2> CurrentContactPoints => new(_currentContactPoints);

    List<ContactPoint2D> _contactPoints = new();

    Collider2D _thisCollider;

    void Start()
    {
        _thisCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        _currentContactPoints.Clear();

        Physics2D.GetContacts(_thisCollider, _contactPoints);

        foreach (var contact in _contactPoints)
        {
            Debug.DrawRay(contact.point, contact.normal * 0.5f, Color.red);
            Debug.Log("Точка контакта: " + contact.point);
            _currentContactPoints.Add(contact.point);
        }

    }
}
