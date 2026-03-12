using System;
using System.Collections.Generic;
using UnityEngine;

public class AttackerSelectionPopup : BasePopup
{
    [SerializeField] private Transform cardContainer;

    [SerializeField] private DinosaurCardUI cardPrefab;

    private readonly List<DinosaurCardUI> spawnedCards = new List<DinosaurCardUI>();

    private Action<Dinosaur> attackerSelectedCallback;

    public void Setup(List<Dinosaur> attackers, Action<Dinosaur> callback)
    {
        attackerSelectedCallback = callback;
        ClearCards();

        for (int index = 0; index < attackers.Count; index++)
        {
            Dinosaur attacker = attackers[index];
            DinosaurCardUI card = Instantiate(cardPrefab, cardContainer);
            card.Bind(attacker, OnAttackerSelected);
            spawnedCards.Add(card);
        }
    }

    private void OnAttackerSelected(Dinosaur selectedAttacker)
    {
        attackerSelectedCallback?.Invoke(selectedAttacker);
        HideWithAnimation();
    }

    private void ClearCards()
    {
        for (int index = 0; index < spawnedCards.Count; index++)
        {
            Destroy(spawnedCards[index].gameObject);
        }

        spawnedCards.Clear();
    }
}