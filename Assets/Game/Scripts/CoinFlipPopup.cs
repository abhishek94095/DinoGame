using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CoinFlipPopup : BasePopup
{
    private Action<bool> resultCallback;
    [SerializeField] private Animator coinAnimator;
    [SerializeField] private Image coinImage;
    [SerializeField] private float flipDuration = 1.2f;
    [SerializeField] private Sprite headsSprite;
    [SerializeField] private Sprite tailsSprite;
    [SerializeField] private Button headsButton;
    [SerializeField] private Button tailsButton;

    public void Setup(Action<bool> callback)
    {
        resultCallback = callback;
    }

    public void ChooseSide(bool isHeads)
    {
        StartCoroutine(ResolveFlip(isHeads));
    }

    private IEnumerator ResolveFlip(bool playerChoice)
    {
        bool coinResult = UnityEngine.Random.value > 0.5f;
        coinImage.sprite = coinResult ? headsSprite : tailsSprite;
        bool playerWon = coinResult == playerChoice;
        coinAnimator.Play("CoinFlip");
        headsButton.interactable = false;
        tailsButton.interactable = false;

        yield return new WaitForSeconds(flipDuration);

        headsButton.interactable = true;
        tailsButton.interactable = true;
        resultCallback?.Invoke(playerWon);
        HideWithAnimation();
    }
}