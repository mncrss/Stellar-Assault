using UnityEngine;

public class Boss : MonoBehaviour, IDamageable
{
    public int health = 40;
    public int scoreValue = 300;

    public float enterSpeed = 1.5f;
    public float moveSpeed = 2f;
    public float stopHeight = 0.8f;

    public GameObject enemyBulletPrefab;
    public float fireInterval = 2f;
    public int bulletsPerFan = 5;
    public float fanAngle = 60f;

    public GameObject explosionPrefab;

    private bool entered = false;
    private float fireTimer = 1f;
    private float dir = 1f;
    private float flashTimeLeft = 0f;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!entered)
        {
            float targetY = Camera.main.ViewportToWorldPoint(new Vector2(0, stopHeight)).y;
            transform.Translate(Vector3.down * enterSpeed * Time.deltaTime, Space.World);
            if (transform.position.y <= targetY) entered = true;
            return;
        }

        Move();
        HandleFire();
        HandleFlash();
    }

    void Move()
    {
        float minX = Camera.main.ViewportToWorldPoint(new Vector2(0, 0)).x + 1.5f;
        float maxX = Camera.main.ViewportToWorldPoint(new Vector2(1, 0)).x - 1.5f;

        float x = transform.position.x + dir * moveSpeed * Time.deltaTime;
        if (x > maxX) { x = maxX; dir = -1f; }
        if (x < minX) { x = minX; dir = 1f; }

        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }

    void HandleFire()
    {
        fireTimer -= Time.deltaTime;
        if (fireTimer > 0f) return;
        fireTimer = fireInterval;

        float step = bulletsPerFan > 1 ? fanAngle / (bulletsPerFan - 1) : 0f;

        for (int i = 0; i < bulletsPerFan; i++)
        {
            float angle = -fanAngle / 2f + step * i;
            GameObject b = Instantiate(enemyBulletPrefab, transform.position, Quaternion.identity);
            b.GetComponent<EnemyBullet>().SetDirection(Vector2.down.Rotate(angle));
        }
    }

    public void TakeDamage(int amount)
    {
        if (!entered) return;

        health -= amount;

        if (health <= 0)
        {
            GameManager.Instance.AddScore(scoreValue);
            Explode();
            Destroy(gameObject);
        }
        else
        {
            flashTimeLeft = 0.08f;
            spriteRenderer.color = Color.red;
        }
    }

    void HandleFlash()
    {
        if (flashTimeLeft > 0f)
        {
            flashTimeLeft -= Time.deltaTime;
            if (flashTimeLeft <= 0f) spriteRenderer.color = Color.white;
        }
    }

    void Explode()
    {
        if (explosionPrefab != null)
        {
            GameObject e = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            e.transform.localScale = Vector3.one * 3f;
        }
        if (AudioManager.Instance != null) AudioManager.Instance.PlayExplosion();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController hit = other.GetComponent<PlayerController>();
        if (hit != null)
        {
            GameManager.Instance.LoseLife(hit);
        }
    }
}