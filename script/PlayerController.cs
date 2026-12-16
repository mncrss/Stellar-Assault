using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
	public GameObject bulletPrefab;
	public float fireRate = 0.25f;
	private float nextFireTime = 0f;

	public float speed = 5f;
	public float maxHeight = 0.4f;

    private float spreadTimeLeft = 0f;
    public bool isSpreadActive = false;

    public GameObject shieldVisual;
    private float shieldTimeLeft = 0f;

    public bool isShielded = false;

    public bool isInvulnerable = false;
    private SpriteRenderer spriteRenderer;
    private Coroutine hitRoutine;

    private ControlScheme scheme;

    public ShipData[] ships;

    public int lives = 3;
    public int maxLives = 3;

    public int playerIndex = 0;

    private VirtualJoystick joystick;
    private FireButton fireButton;

    public GameObject explosionPrefab;

    void Start()
	{
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (ships != null && ships.Length > 0)
        {
            int i = Mathf.Clamp(GameSettings.GetSelectedShip(playerIndex), 0, ships.Length - 1);
            ApplyShip(ships[i]);
        }
        scheme = GetScheme();

        if (playerIndex == 0)
        {
            joystick = FindAnyObjectByType<VirtualJoystick>();
            fireButton = FindAnyObjectByType<FireButton>();
        }
    }

	void Update()
	{
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;
        Move();
		Shoot();
        HandleSpread();
        HandleShield();
    }

    void Awake()
    {
        if (playerIndex == 1 && GameSettings.GetPlayerCount() < 2)
        {
            gameObject.SetActive(false);
        }
    }

    void Move()
	{
        KeyCode left, right, up, down;

        if (scheme == ControlScheme.WASD)
        {
            left = KeyCode.A; right = KeyCode.D; up = KeyCode.W; down = KeyCode.S;
        }
        else
        {
            left = KeyCode.LeftArrow; right = KeyCode.RightArrow; up = KeyCode.UpArrow; down = KeyCode.DownArrow;
        }

        float x = (Input.GetKey(right) ? 1f : 0f) - (Input.GetKey(left) ? 1f : 0f);
        float y = (Input.GetKey(up) ? 1f : 0f) - (Input.GetKey(down) ? 1f : 0f);

        if (joystick != null && joystick.Value.sqrMagnitude > 0.04f)
        {
            x = joystick.Value.x;
            y = joystick.Value.y;
        }

        Vector2 direction = new Vector2(x, y).normalized;

		Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
		Vector2 max = Camera.main.ViewportToWorldPoint(new Vector2(1, maxHeight));

		max.x = max.x - 0.225f;
		min.x = min.x + 0.225f;

		max.y = max.y - 0.285f;
		min.y = min.y + 0.285f;

		Vector2 pos = transform.position;

		pos += direction * speed * Time.deltaTime;

		pos.x = Mathf.Clamp(pos.x, min.x, max.x);
		pos.y = Mathf.Clamp(pos.y, min.y, max.y);

		transform.position = pos;
	}

    void Shoot()
    {
        KeyCode fireKey = (TwoPlayers && playerIndex == 1) ? KeyCode.Return : KeyCode.Space;
        bool firePressed = Input.GetKey(fireKey) || (fireButton != null && fireButton.IsPressed);

        if (firePressed && Time.time >= nextFireTime)
        {
            if (isSpreadActive)
            {
                FireSpread();
            }
            else
            {
                Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            }
            nextFireTime = Time.time + fireRate;
            if (AudioManager.Instance != null) 
                AudioManager.Instance.PlayShoot();
        }
    }

    void FireSpread()
    {
        SpawnSpreadBullet(Vector2.up);
        SpawnSpreadBullet(Vector2.up.Rotate(20f));
        SpawnSpreadBullet(Vector2.up.Rotate(-20f));
    }

    void SpawnSpreadBullet(Vector2 direction)
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.transform.up = direction.normalized;
    }

    public void ActivateSpreadShot(float duration)
    {
        spreadTimeLeft = duration;
        isSpreadActive = true;
    }

    void HandleSpread()
    {
        if (spreadTimeLeft > 0f)
        {
            spreadTimeLeft -= Time.deltaTime;
            if (spreadTimeLeft <= 0f)
            {
                isSpreadActive = false;
            }
        }
    }

    public void ActivateShield(float duration)
    {
        shieldTimeLeft = duration;
        isShielded = true;
        if (shieldVisual != null) shieldVisual.SetActive(true);
    }

    void HandleShield()
    {
        if (isShielded)
        {
            shieldTimeLeft -= Time.deltaTime;
            if (shieldTimeLeft <= 0f)
            {
                isShielded = false;
                if (shieldVisual != null) shieldVisual.SetActive(false);
            }
        }
    }

    public void StartHitInvulnerability(float duration = 1.5f)
    {
        if (hitRoutine != null)
        {
            StopCoroutine(hitRoutine);
        }
        hitRoutine = StartCoroutine(HitInvulnerabilityRoutine(duration));
    }

    IEnumerator HitInvulnerabilityRoutine(float duration)
    {
        isInvulnerable = true;

        bool faded = false;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            faded = !faded;
            spriteRenderer.SetAlpha(faded ? 0.3f : 1f);
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        spriteRenderer.SetAlpha(1f);
        isInvulnerable = false;
        hitRoutine = null;
    }

    void ApplyShip(ShipData data)
    {
        spriteRenderer.sprite = data.GetSprite(playerIndex);
        speed = data.speed;
        fireRate = data.fireRate;
    }

    bool TwoPlayers
    {
        get { return GameSettings.GetPlayerCount() == 2; }
    }

    ControlScheme GetScheme()
    {
        if (TwoPlayers)
        {
            return (playerIndex == 0) ? ControlScheme.WASD : ControlScheme.Arrows;
        }
        return GameSettings.GetControlScheme();
    }


    public void Die()
    {
        if (explosionPrefab != null)
        {
            GameObject e = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            e.transform.localScale = Vector3.one * 1.5f;
        }
        if (AudioManager.Instance != null) AudioManager.Instance.PlayExplosion();

        gameObject.SetActive(false);
    }
}
