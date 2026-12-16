using UnityEngine;

public static class GameSettings
{
    private const string VolumeKey = "Volume";
    private const string QualityKey = "Quality";
    private const string ControlsKey = "Controls";
    private const string ShipKey = "Ship";
    private const string PlayersKey = "Players";
    private const string DifficultyKey = "Difficulty";
    private const string LoadKey = "LoadRequested";

    public static float GetVolume()
    {
        return PlayerPrefs.GetFloat(VolumeKey, 1f);
    }

    public static void SetVolume(float value)
    {
        PlayerPrefs.SetFloat(VolumeKey, value);
        PlayerPrefs.Save();
        AudioListener.volume = value;
    }

    public static int GetQuality()
    {
        return PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());
    }

    public static void SetQuality(int index)
    {
        PlayerPrefs.SetInt(QualityKey, index);
        PlayerPrefs.Save();
        QualitySettings.SetQualityLevel(index);
    }

    public static void ApplySavedSettings()
    {
        AudioListener.volume = GetVolume();
        QualitySettings.SetQualityLevel(GetQuality());
    }

    public static ControlScheme GetControlScheme()
    {
        return (ControlScheme)PlayerPrefs.GetInt(ControlsKey, 0);
    }

    public static void SetControlScheme(ControlScheme scheme)
    {
        PlayerPrefs.SetInt(ControlsKey, (int)scheme);
        PlayerPrefs.Save();
    }

    public static int GetSelectedShip()
    {
        return PlayerPrefs.GetInt(ShipKey, 0);
    }

    public static void SetSelectedShip(int index)
    {
        PlayerPrefs.SetInt(ShipKey, index);
        PlayerPrefs.Save();
    }

    public static int GetPlayerCount()
    {
        return PlayerPrefs.GetInt(PlayersKey, 1);
    }

    public static void SetPlayerCount(int count)
    {
        PlayerPrefs.SetInt(PlayersKey, count);
        PlayerPrefs.Save();
    }

    public static int GetSelectedShip(int playerIndex)
    {
        return PlayerPrefs.GetInt(ShipKey + playerIndex, 0);
    }

    public static void SetSelectedShip(int playerIndex, int index)
    {
        PlayerPrefs.SetInt(ShipKey + playerIndex, index);
        PlayerPrefs.Save();
    }

    public static Difficulty GetDifficulty()
    {
        return (Difficulty)PlayerPrefs.GetInt(DifficultyKey, (int)Difficulty.Normal);
    }

    public static void SetDifficulty(Difficulty difficulty)
    {
        PlayerPrefs.SetInt(DifficultyKey, (int)difficulty);
        PlayerPrefs.Save();
    }

    public static float GetTimeMultiplier()
    {
        switch (GetDifficulty())
        {
            case Difficulty.Easy: 
                return 1.3f;
            case Difficulty.Hard: 
                return 0.5f;
            default: 
                return 1f;
        }
    }

    public static bool IsLoadRequested()
    {
        return PlayerPrefs.GetInt(LoadKey, 0) == 1;
    }

    public static void SetLoadRequested(bool value)
    {
        PlayerPrefs.SetInt(LoadKey, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool IsPhone()
    {
        return Application.isMobilePlatform
            || SystemInfo.deviceType == DeviceType.Handheld
            || Screen.width < Screen.height;
    }
}