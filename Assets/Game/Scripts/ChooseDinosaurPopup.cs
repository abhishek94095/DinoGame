using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ChooseDinosaurPopup : BasePopup
{
    [SerializeField] private int teamSize = 2;

    private List<DinosaurData> availableDinosaurs;
    private List<DinosaurData> selectedDinosaurs;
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
        for (int index = 0; index < availableDinosaurs.Count; index++)
        {
            DinosaurData dinosaurData = availableDinosaurs[index];
            Debug.Log("Available Dinosaur: " + dinosaurData.Name);
        }
    }

    public void SelectDinosaur(DinosaurData dinosaurData)
    {
        if (selectedDinosaurs.Contains(dinosaurData)) return;

        if (selectedDinosaurs.Count >= teamSize) return;

        selectedDinosaurs.Add(dinosaurData);
    }

    public void RandomSelect()
    {
        List<DinosaurData> shuffledDinosaurs;
        List<DinosaurData> randomSelection;

        shuffledDinosaurs = availableDinosaurs.OrderBy(dinosaur => UnityEngine.Random.value).ToList();
        randomSelection = shuffledDinosaurs.Take(teamSize).ToList();
        selectedDinosaurs = randomSelection;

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
}