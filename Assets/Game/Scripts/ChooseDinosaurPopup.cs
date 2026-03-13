using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ChooseDinosaurPopup : BasePopup
{
    [SerializeField] private int teamSize = 2;
    [SerializeField] private Transform cardContainer;
    [SerializeField] private DinosaurCardUI cardPrefab;

    private List<DinosaurData> availableDinosaurs;
    private List<DinosaurData> selectedDinosaurs;
    private readonly List<DinosaurCardUI> spawnedCards = new();
    private Action<List<DinosaurData>> selectionCompleted;

    public void Setup(List<DinosaurData> dinosaurs, Action<List<DinosaurData>> callback)
    {
        availableDinosaurs = dinosaurs;
        selectionCompleted = callback;
        selectedDinosaurs = new List<DinosaurData>();
        PopulateDinosaurList();
    }

    private void PopulateDinosaurList()
    {
        ClearCards();

        for (int index = 0; index < availableDinosaurs.Count; index++)
        {
            DinosaurData dinosaurData = availableDinosaurs[index];
            DinosaurCardUI card = Instantiate(cardPrefab, cardContainer);
            card.Bind(dinosaurData, OnCardSelected);
            spawnedCards.Add(card);
        }
    }

    private void OnCardSelected(DinosaurData dinosaurData)
    {
        SelectDinosaur(dinosaurData);
    }

    public void SelectDinosaur(DinosaurData dinosaurData)
    {
        if (selectedDinosaurs.Contains(dinosaurData)) return;

        if (selectedDinosaurs.Count >= teamSize)
        {
            Debug.Log("Team already full.");
            return;
        }

        selectedDinosaurs.Add(dinosaurData);
        Debug.Log("Selected Dinosaur: " + dinosaurData.Name);
    }

    public void RandomSelect()
    {
        List<DinosaurData> shuffledDinosaurs = availableDinosaurs.OrderBy(dinosaur => UnityEngine.Random.value).ToList();
        selectedDinosaurs = shuffledDinosaurs.Take(teamSize).ToList();
        ConfirmSelection();
    }

    public void ConfirmSelection()
    {
        if (selectedDinosaurs.Count != teamSize)
        {
            Debug.Log("Please select " + teamSize + " dinosaurs.");
            return;
        }

        selectionCompleted?.Invoke(selectedDinosaurs);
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