using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Battle/Dinosaur Database")]
public class DinosaurDatabase : ScriptableObject
{
    public List<DinosaurData> dinosaurs;
}