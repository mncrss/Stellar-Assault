using UnityEngine;

public class TutorialMenu : MonoBehaviour
{
    public GameObject tutorialPanel;
    public GameObject[] pages;
    public GameObject prevButton;
    public GameObject nextButton;

    private int index;

    public void Open()
    {
        index = 0;
        tutorialPanel.SetActive(true);
        ShowPage();
    }

    public void Close()
    {
        tutorialPanel.SetActive(false);
    }

    public void Next()
    {
        if (index < pages.Length - 1)
        {
            index++;
            ShowPage();
        }
    }

    public void Previous()
    {
        if (index > 0)
        {
            index--;
            ShowPage();
        }
    }

    void ShowPage()
    {
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(i == index);
        }

        prevButton.SetActive(index > 0);
        nextButton.SetActive(index < pages.Length - 1);
    }
}