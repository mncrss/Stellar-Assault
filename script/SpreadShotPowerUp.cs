public class SpreadShotPowerUp : PowerUp
{
    public float duration = 8f;

    protected override void Apply(PlayerController player)
    {
        player.ActivateSpreadShot(duration);
    }
}