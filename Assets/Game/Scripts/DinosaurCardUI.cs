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
    private DinosaurData boundData;

    private Action<Dinosaur> dinosaurCallback;
    private Action<DinosaurData> dataCallback;

    public void Bind(DinosaurData data, Action<DinosaurData> callback)
    {
        boundData = data;
        dataCallback = callback;
        iconImage.sprite = data.Icon;
        nameText.text = data.Name;
        attackText.text = data.AttackPower.ToString();
        healthText.text = data.Health.ToString();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnDataClicked);
    }

    public void Bind(Dinosaur dinosaur, Action<Dinosaur> callback)
    {
        boundDinosaur = dinosaur;
        dinosaurCallback = callback;
        iconImage.sprite = dinosaur.Icon;
        nameText.text = dinosaur.Name;
        attackText.text = dinosaur.AttackPower.ToString();
        healthText.text = dinosaur.Health.ToString();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnDinosaurClicked);
    }

    private void OnDataClicked()
    {
        dataCallback?.Invoke(boundData);
    }

    private void OnDinosaurClicked()
    {
        dinosaurCallback?.Invoke(boundDinosaur);
    }
}