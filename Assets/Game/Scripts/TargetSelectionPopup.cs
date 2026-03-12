using System;
using System.Collections.Generic;
using UnityEngine;

public class TargetSelectionPopup : BasePopup
{
    [SerializeField] private Transform cardContainer;
    [SerializeField] private DinosaurCardUI cardPrefab;

    private readonly List<DinosaurCardUI> spawnedCards = new List<DinosaurCardUI>();
    private Action<Dinosaur> targetSelectedCallback;

    public void Setup(List<Dinosaur> targets, Action<Dinosaur> callback)
    {
        targetSelectedCallback = callback;
        ClearCards();

        for (int index = 0; index < targets.Count; index++)
        {
            Dinosaur target = targets[index];
            DinosaurCardUI card = Instantiate(cardPrefab, cardContainer);
            card.Bind(target, OnTargetSelected);
            spawnedCards.Add(card);
        }
    }

    private void OnTargetSelected(Dinosaur target)
    {
        targetSelectedCallback?.Invoke(target);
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