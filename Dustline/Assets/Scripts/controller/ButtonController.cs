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
        Application.Quit();
    }

    public void onButtonStartClick()
    {
        appController.loadTheChoice();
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
}
