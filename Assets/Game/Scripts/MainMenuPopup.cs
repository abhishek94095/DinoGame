using UnityEngine;

public class MainMenuPopup : MonoBehaviour
{
    public void OnStartButtonPressed()
    {
        gameObject.SetActive(false);
        BattleManager.Instance.StartGame();
    }
}