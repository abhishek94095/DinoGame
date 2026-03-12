using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndPopup : BasePopup
{
    public void ShowResult(string winner)
    {
        Debug.Log("Winner: " + winner);
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainScene");
    }
}