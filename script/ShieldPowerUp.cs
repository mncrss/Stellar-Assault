public class ShieldPowerUp : PowerUp
{
    public float duration = 6f;

    protected override void Apply(PlayerController player)
    {
        player.ActivateShield(duration);
    }
}