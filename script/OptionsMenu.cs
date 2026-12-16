using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionsMenu : MonoBehaviour
{
    public GameObject optionsPanel;
    public Slider volumeSlider;
    public TMP_Dropdown qualityDropdown;
    public TMP_Dropdown controlsDropdown;
    public TMP_Dropdown difficultyDropdown;

    public GameObject[] phoneHidden;

    void Start()
    {
        if (GameSettings.IsPhone())
        {
            foreach (GameObject g in phoneHidden) g.SetActive(false);
        }

        GameSettings.ApplySavedSettings();
        volumeSlider.value = GameSettings.GetVolume();
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new System.Collections.Generic.List<string>(QualitySettings.names));
        qualityDropdown.value = GameSettings.GetQuality();
        controlsDropdown.ClearOptions();
        controlsDropdown.AddOptions(new System.Collections.Generic.List<string>(System.Enum.GetNames(typeof(ControlScheme))));
        controlsDropdown.value = (int)GameSettings.GetControlScheme();
        difficultyDropdown.ClearOptions();
        difficultyDropdown.AddOptions(new System.Collections.Generic.List<string>(System.Enum.GetNames(typeof(Difficulty))));
        difficultyDropdown.value = (int)GameSettings.GetDifficulty();
    }

    public void OpenOptions()
    {
        optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
    }

    public void OnVolumeChanged(float value)
    {
        GameSettings.SetVolume(value);
    }

    public void OnQualityChanged(int index)
    {
        GameSettings.SetQuality(index);
    }

    public void OnControlsChanged(int index)
    {
        GameSettings.SetControlScheme((ControlScheme)index);
    }

    public void OnDifficultyChanged(int index)
    {
        GameSettings.SetDifficulty((Difficulty)index);
    }
}