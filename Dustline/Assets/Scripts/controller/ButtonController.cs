using UnityEngine;

public class ButtonController : MonoBehaviour
{
    private AppController appController;

    private void Awake()
    {
        appController = Finder.AppController;
    }

    public void onButtonLeaveClick()
    {
        appController.Exit();
    }

    public void onButtonStartClick()
    {
        appController.loadTheChoice();
    }

    public void onButtonReplayClick()
    {
        appController.RestartGame();
    }

    private void loadFirstLevel()
    {
        appController.loadNextLevel();
    }

    public void loadWithOnePlayer()
    {
        appController.twoPlayers = false;
        loadFirstLevel();
    }

    public void loadWithTwoPlayers()
    {
        appController.twoPlayers = true;
        loadFirstLevel();
    }

    public void openCredits()
    {
        appController.LoadCreditScene();
    }
}
