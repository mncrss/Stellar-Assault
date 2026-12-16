using UnityEngine;
using System.Collections;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 5f;
    public float lifeTime = 5f;

    private Vector2 _direction = Vector2.down;

    void Start()
    {
        transform.up = _direction;
        Destroy(gameObject, lifeTime);
    }

    public void SetDirection(Vector2 direction)
    {
        _direction = direction.normalized;
        transform.up = _direction;
    }

    void Update()
    {
        transform.position += (Vector3)(_direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController hit = other.GetComponent<PlayerController>();
        if (hit != null)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoseLife(hit);
            }
            Destroy(gameObject);
        }
    }
}
