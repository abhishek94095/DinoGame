using System.Collections.Generic;
using System.Linq;

public class Team
{
    public List<Dinosaur> Dinosaurs = new List<Dinosaur>();

    public bool IsDefeated()
    {
        return Dinosaurs.All(d => !d.IsAlive);
    }

    public List<Dinosaur> GetAlive()
    {
        return Dinosaurs.Where(d => d.IsAlive).ToList();
    }
}