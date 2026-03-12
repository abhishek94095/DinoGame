using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DinosaurCardUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI attackText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Button button;

    private Dinosaur boundDinosaur;
    private Action<Dinosaur> clickCallback;

    public void Bind(Dinosaur dinosaur, Action<Dinosaur> callback)
    {
        boundDinosaur = dinosaur;
        clickCallback = callback;
        iconImage.sprite = dinosaur.GetIcon();
        nameText.text = dinosaur.GetName();
        attackText.text = "ATK: " + dinosaur.AttackPower;
        healthText.text = "HP: " + dinosaur.GetHealth();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClicked);
    }

    private void OnClicked()
    {
        clickCallback?.Invoke(boundDinosaur);
    }
}