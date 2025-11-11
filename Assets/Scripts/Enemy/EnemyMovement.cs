using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private Vector2 _movementDirection = Vector2.zero;
    private Collider2D _playerCollider;
    [SerializeField]
    private float _movementSpeed = 5f;
    
    void Start()
    {
        _playerCollider = GameObject.FindGameObjectWithTag("Player").transform.GetChild(2).GetComponent<Collider2D>();
    }

    void Update()
    {
        _movementDirection = Physics2D.ClosestPoint(transform.position, _playerCollider) - new Vector2(transform.position.x, transform.position.y);
        _movementDirection.Normalize();
        transform.GetChild(0).GetComponent<SpriteRenderer>().flipX = _movementDirection.x < 0;
        transform.Translate(_movementDirection * _movementSpeed * Time.deltaTime);
    }
}
