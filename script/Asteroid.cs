using UnityEngine;

public class Asteroid : MonoBehaviour, IDamageable
{
    public float fallSpeed = 1.5f;
    public float rotationSpeed = 40f;
    public int health = 3;
    public int scoreValue = 20;

    private SpriteRenderer spriteRenderer;
    private float flashTimeLeft = 0f;

    public GameObject explosionPrefab;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (Random.value < 0.5f) rotationSpeed = -rotationSpeed;
    }

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

        HandleFlash();

        if (transform.IsBelowScreen())
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;

        if (health <= 0)
        {
            GameManager.Instance.AddScore(scoreValue);
            Explode();
            Destroy(gameObject);
        }
        else
        {
            flashTimeLeft = 0.1f;
            spriteRenderer.color = Color.red;
        }
    }

    void HandleFlash()
    {
        if (flashTimeLeft > 0f)
        {
            flashTimeLeft -= Time.deltaTime;
            if (flashTimeLeft <= 0f)
            {
                spriteRenderer.color = Color.white;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController hit = other.GetComponent<PlayerController>();
        if (hit != null)
        {
            GameManager.Instance.LoseLife(hit);
            Explode();
            Destroy(gameObject);
        }
    }

    void Explode()
    {
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }
        if (AudioManager.Instance != null) AudioManager.Instance.PlayExplosion();
    }
}