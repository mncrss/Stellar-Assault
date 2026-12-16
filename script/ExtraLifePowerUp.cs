public class ExtraLifePowerUp : PowerUp
{
    protected override void Apply(PlayerController player)
    {
        GameManager.Instance.AddLife(player);
    }
}