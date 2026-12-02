using UnityEngine;

public class ButtonController : MonoBehaviour
{


    public void onButtonLeaveClick()
    {
        Application.Quit();
    }

    public void onButtonStartClick()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("level_4");
    }
}

