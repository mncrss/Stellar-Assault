using UnityEngine;

public abstract class PowerUp : MonoBehaviour
{
    public float fallSpeed = 2f;

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        if (transform.IsBelowScreen())
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            Apply(player);
            if (AudioManager.Instance != null) 
                AudioManager.Instance.PlayPowerUp();
            Destroy(gameObject);
        }
    }

    protected abstract void Apply(PlayerController player);
}