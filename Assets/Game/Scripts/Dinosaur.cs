using System;
using UnityEngine;

public class Dinosaur : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    private DinosaurData dinosaurData;
    private int currentHealth;

    public Team OwnerTeam { get; private set; }

    public int Speed
    {
        get { return dinosaurData.Speed; }
    }

    public int AttackPower
    {
        get { return dinosaurData.AttackPower; }
    }

    public bool IsAlive
    {
        get { return currentHealth > 0; }
    }

    public void Initialize(DinosaurData data, Team ownerTeam)
    {
        dinosaurData = data;
        currentHealth = data.Health;
        OwnerTeam = ownerTeam;

        spriteRenderer.sprite = data.Icon;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }
    }

    public string GetName()
    {
        return dinosaurData.Name;
    }

    public int GetHealth()
    {
        return currentHealth;
    }

    public Sprite GetIcon()
    {
        return dinosaurData.Icon;
    }
}