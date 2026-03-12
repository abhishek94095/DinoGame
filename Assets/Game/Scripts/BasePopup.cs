using UnityEngine;
using DG.Tweening;

public class BasePopup : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    protected virtual void Awake()
    {
        canvasGroup.alpha = 0;
        transform.localScale = Vector3.zero;
    }

    public virtual void Show()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
    }

    public virtual void Hide()
    {
        gameObject.SetActive(false);
    }

    public void ShowWithAnimation()
    {
        Show();
        canvasGroup.DOFade(1f, 0.25f);
        transform.DOScale(1f, 0.25f).SetEase(Ease.OutBack);
    }

    public void HideWithAnimation()
    {
        canvasGroup.DOFade(0f, 0.2f);
        transform.DOScale(0f, 0.2f).OnComplete(() => Hide());
    }
}