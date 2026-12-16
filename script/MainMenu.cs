using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject creditsPanel;
    public TextMeshProUGUI leaderboardText;

    public GameObject shipSelectPanel;

    public Toggle onePlayerToggle;
    public Toggle twoPlayersToggle;
    public GameObject player2Selector;

    public GameObject continueButton;

    public void OnOnePlayerToggled(bool isOn)
    {
        if (isOn) SetPlayers(1);
    }

    public void OnTwoPlayersToggled(bool isOn)
    {
        if (isOn) SetPlayers(2);
    }

    void SetPlayers(int count)
    {
        GameSettings.SetPlayerCount(count);
        player2Selector.SetActive(count == 2);
    }

    void Start()
    {
        ShowLeaderboard();
            continueButton.SetActive(new SaveSystem().HasSave());

            int count = GameSettings.GetPlayerCount();

        if (IsPhone())
        {
                count = 1;
                GameSettings.SetPlayerCount(1);
                onePlayerToggle.gameObject.SetActive(false);
                twoPlayersToggle.gameObject.SetActive(false);
        }

            onePlayerToggle.SetIsOnWithoutNotify(count == 1);
            twoPlayersToggle.SetIsOnWithoutNotify(count == 2);
            player2Selector.SetActive(count == 2);
    }

    bool IsPhone()
    {
        return Application.isMobilePlatform
            || SystemInfo.deviceType == DeviceType.Handheld
            || Screen.width < Screen.height;
    }

    void ShowLeaderboard()
    {
        LeaderboardData data = LeaderboardStorage.Load();

        if (data.entries.Count == 0)
        {
            leaderboardText.text = "Nessun punteggio";
            return;
        }

        string text = "Top 5\n\n";
        for (int i = 0; i < data.entries.Count; i++)
        {
            text += (i + 1) + ".  " + data.entries[i].score + "   (" + data.entries[i].date + ")\n";
        }

        leaderboardText.text = text;
    }

    public void PlayGame()
    {
        GameSettings.SetLoadRequested(false);
        SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }

    public void OpenCredits()
    {
        creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
    }

    public void OpenShipSelect()
    {
        shipSelectPanel.SetActive(true);
    }

    public void CloseShipSelect()
    {
        shipSelectPanel.SetActive(false);
    }

    public void ContinueGame()
    {
        SaveSystem saveSystem = new SaveSystem();
        if (!saveSystem.HasSave()) return;

        SaveData data = saveSystem.Load();
        GameSettings.SetPlayerCount(data.playerCount);
        GameSettings.SetLoadRequested(true);
        SceneManager.LoadScene("SampleScene");
    }
}