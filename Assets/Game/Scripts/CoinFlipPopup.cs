using UnityEngine;

public class CoinFlipPopup : BasePopup
{
    private System.Action<bool> resultCallback;

    public void Setup(System.Action<bool> callback)
    {
        resultCallback = callback;
    }

    public void ChooseHeads()
    {
        ResolveFlip(true);
    }

    public void ChooseTails()
    {
        ResolveFlip(false);
    }

    private void ResolveFlip(bool playerChoice)
    {
        bool coinResult = Random.value > 0.5f;
        bool playerWon = coinResult == playerChoice;

        resultCallback?.Invoke(playerWon);
        HideWithAnimation();
    }
}