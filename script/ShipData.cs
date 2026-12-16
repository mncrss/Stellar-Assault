using UnityEngine;

[CreateAssetMenu(fileName = "NewShip", menuName = "Game/Ship Data")]
public class ShipData : ScriptableObject
{
    public string shipName;
    public float speed = 5f;
    public float fireRate = 0.25f;

    public Sprite sprite;     
    public Sprite spriteP2;   

    public Sprite GetSprite(int playerIndex)
    {
        return (playerIndex == 1 && spriteP2 != null) ? spriteP2 : sprite;
    }
}