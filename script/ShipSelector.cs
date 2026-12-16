using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShipSelector : MonoBehaviour
{
    public ShipData[] ships;
    public Image previewImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI statsText;
    public int playerIndex = 0;
    private int index;

    void Start()
    {
        index = Mathf.Clamp(GameSettings.GetSelectedShip(playerIndex), 0, ships.Length - 1);
        Refresh();
    }

    void SaveAndRefresh()
    {
        GameSettings.SetSelectedShip(playerIndex, index);
        Refresh();
    }

    void Refresh()
    {
        ShipData data = ships[index];
        previewImage.sprite = data.GetSprite(playerIndex);
        nameText.text = data.shipName;
        statsText.text = "Speed: " + data.speed + "\nFire Rate: " + data.fireRate;
    }

    public void Next()
    {
        index = (index + 1) % ships.Length;
        SaveAndRefresh();
    }

    public void Previous()
    {
        index = (index - 1 + ships.Length) % ships.Length;
        SaveAndRefresh();
    }
}