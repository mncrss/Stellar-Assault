using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour, IDamageable
{
    public float speed = 2f;
    public int health = 1;
    public int scoreValue = 10;

    public GameObject enemyBulletPrefab;
    public float minFireInterval = 1.5f;
    public float maxFireInterval = 3.5f;

    public GameObject[] powerUpPrefabs;
    public float dropChance = 0.25f;
    private static ShuffleBag<GameObject> powerUpBag;

    public GameObject explosionPrefab;

    public float dodgeChance = 0.3f;
    public float dodgeSpeed = 3f;
    public float dodgeDistance = 3f;
    public Sprite dodgerSprite;
    public int dodgerScoreValue = 20;
    public float dodgeMargin = 0f;
    private bool canDodge;
    private float dodgeTimeLeft = 0f;
    private float dodgeDir = 0f;

    void Start()
    {
        canDodge = Random.value < dodgeChance;

        if (canDodge)
        {
            if (dodgerSprite != null)
            {
                GetComponent<SpriteRenderer>().sprite = dodgerSprite;
            }
            scoreValue = dodgerScoreValue;
        }

        float m = GameSettings.GetTimeMultiplier();
        minFireInterval *= m;
        maxFireInterval *= m;
        StartCoroutine(ShootRoutine());
    }   

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);
        Dodge();
        if (transform.IsBelowScreen())
        {
            Destroy(gameObject);
        }
    }

    bool CanShoot()
    {
        float top = Camera.main.ViewportToWorldPoint(new Vector2(0, 1)).y;
        if (transform.position.y > top) return false;

        Transform target = GetTarget();
        if (target != null)
        {
            return transform.position.y > target.position.y + 1f;
        }

        float middle = Camera.main.ViewportToWorldPoint(new Vector2(0, 0.5f)).y;
        return transform.position.y > middle;
    }

    void FireAtPlayer()
    {
        if (!CanShoot()) return;

        GameObject bullet = Instantiate(enemyBulletPrefab, transform.position, Quaternion.identity);

        Transform target = GetTarget();
        if (target != null)
        {
            Vector2 direction = target.position - bullet.transform.position;
            bullet.GetComponent<EnemyBullet>().SetDirection(direction);
        }
    }

    IEnumerator ShootRoutine()
    {
        yield return new WaitForSeconds(Random.Range(minFireInterval, maxFireInterval));

        while (true)
        {
            FireAtPlayer(); 
            yield return new WaitForSeconds(Random.Range(minFireInterval, maxFireInterval));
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

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            GameManager.Instance.AddScore(scoreValue);
            TryDropPowerUp();
            Explode();
            Destroy(gameObject);
        }
    }

    void TryDropPowerUp()
    {
        if (powerUpPrefabs.Length == 0) return;
        if (Random.value > dropChance) return;

        if (powerUpBag == null)
        {
            powerUpBag = new ShuffleBag<GameObject>(powerUpPrefabs);
        }

        GameObject prefab = powerUpBag.Next();
        Instantiate(prefab, transform.position, Quaternion.identity);
    }

    void Explode()
    {
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }
        if (AudioManager.Instance != null) AudioManager.Instance.PlayExplosion();
    }

    void Dodge()
    {
        if (!canDodge) return;

        if (dodgeTimeLeft > 0f)
        {
            MoveSideways();
            dodgeTimeLeft -= Time.deltaTime;
            return;
        }

        Vector2 size = new Vector2(GetComponent<Collider2D>().bounds.size.x + dodgeMargin * 2f, 0.2f);
        RaycastHit2D[] hits = Physics2D.BoxCastAll(transform.position, size, 0f, Vector2.down, dodgeDistance);
        Debug.DrawRay(transform.position, Vector2.down * dodgeDistance, Color.yellow);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.GetComponent<Bullet>() != null)
            {
                dodgeDir = (transform.position.x >= hit.collider.transform.position.x) ? 1f : -1f;
                dodgeTimeLeft = 0.3f;
                return;
            }
        }
    }

    void MoveSideways()
    {
        float minX = Camera.main.ViewportToWorldPoint(new Vector2(0, 0)).x + 0.5f;
        float maxX = Camera.main.ViewportToWorldPoint(new Vector2(1, 0)).x - 0.5f;

        float newX = transform.position.x + dodgeDir * dodgeSpeed * Time.deltaTime;
        transform.position = new Vector3(Mathf.Clamp(newX, minX, maxX), transform.position.y, transform.position.z);
    }

    Transform GetTarget()
    {
        PlayerController[] players = FindObjectsByType<PlayerController>();

        Transform nearest = null;
        float best = float.MaxValue;

        foreach (PlayerController p in players)
        {
            float d = Vector2.Distance(transform.position, p.transform.position);
            if (d < best)
            {
                best = d;
                nearest = p.transform;
            }
        }
        return nearest;
    }
}