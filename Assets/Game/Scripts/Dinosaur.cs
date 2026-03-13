using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Dinosaur : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private TextMeshPro healthText;
    [SerializeField] private GameObject selectionIndicator;

    private DinosaurData dinosaurData;
    private int currentHealth;
    private Action<Dinosaur> clickCallback;

    public Team OwnerTeam { get; private set; }

    public int AttackPower => dinosaurData.AttackPower;
    public int Speed => dinosaurData.Speed;
    public bool IsAlive => currentHealth > 0;
    public string Name => dinosaurData.Name;
    public int Health => currentHealth;
    public Sprite Icon => dinosaurData.Icon;
    public void Initialize(DinosaurData data, Team team)
    {
        dinosaurData = data;
        OwnerTeam = team;
        currentHealth = data.Health;
        spriteRenderer.sprite = data.Icon;
        UpdateHealthUI();
    }

    public void SetClickable(Action<Dinosaur> callback)
    {
        clickCallback = callback;
    }

    public void OnPointerClick(PointerEventData eventData)
    {

        if (!IsAlive)
            return;

        clickCallback?.Invoke(this);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        UpdateHealthUI();
    }

    private void Die()
    {
        spriteRenderer.color = Color.gray;
    }

    public void SetSelected(bool value)
    {
        if (selectionIndicator != null)
        {
            selectionIndicator.SetActive(value);
        }
    }

    private void UpdateHealthUI()
    {
        healthText.text = currentHealth.ToString();
    }
}